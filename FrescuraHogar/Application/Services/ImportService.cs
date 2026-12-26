using Application.Interfaces;
using Application.Models;
using Application.Models.Responses;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using Domain.Interfaces;

namespace Application.Services;

/// <summary>Importa los costos de la lista de un proveedor, en dos etapas: analizar y aplicar.</summary>
public class ImportService : IImportService
{
    private const int MaxRows = 20_000;
    private const int MaxCodeLength = 50;
    private const decimal MaxCost = 999_999_999;

    private readonly IEnumerable<IFileImporter> _importers;
    private readonly ISupplierRepository _supplierRepository;
    private readonly IProductRepository _productRepository;
    private readonly IProductSupplierRepository _productSupplierRepository;
    private readonly IPriceHistoryRepository _priceHistoryRepository;
    private readonly IExchangeRateService _exchangeRateService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly SalePriceCalculator _calculator;

    public ImportService(
        IEnumerable<IFileImporter> importers,
        ISupplierRepository supplierRepository,
        IProductRepository productRepository,
        IProductSupplierRepository productSupplierRepository,
        IPriceHistoryRepository priceHistoryRepository,
        IExchangeRateService exchangeRateService,
        IUnitOfWork unitOfWork,
        SalePriceCalculator calculator)
    {
        _importers = importers;
        _supplierRepository = supplierRepository;
        _productRepository = productRepository;
        _productSupplierRepository = productSupplierRepository;
        _priceHistoryRepository = priceHistoryRepository;
        _exchangeRateService = exchangeRateService;
        _unitOfWork = unitOfWork;
        _calculator = calculator;
    }

    public async Task<ImportResponse> ImportPrices(
        int supplierId, string fileName, Stream file, bool confirm, int userId)
    {
        var rows = ReadRows(fileName, file);

        // Si otro usuario cambia un producto mientras se guarda, se analiza todo de nuevo.
        return await _unitOfWork.ExecuteWithRetryAsync(async () =>
        {
            var supplier = await FindActiveSupplier(supplierId);
            var changes = await Analyze(supplierId, rows);
            var exchangeRate = changes.Exists(change => change.NeedsExchangeRate)
                ? await _exchangeRateService.GetCurrent()
                : null;

            foreach (var change in changes)
                CalculateSalePrice(change, exchangeRate);

            var apply = confirm && !changes.Exists(change => change.Status == ImportRowStatus.Error);
            var response = new ImportResponse
            {
                Applied = apply,
                SupplierName = supplier.BusinessName,
                ExchangeRate = exchangeRate,
                Rows = changes.ConvertAll(ToResponse)
            };

            if (apply)
            {
                foreach (var change in changes)
                    Apply(change, supplierId, exchangeRate, userId, $"Importación de {supplier.BusinessName}");

                await _unitOfWork.SaveChangesAsync();
            }

            return response;
        });
    }

    private List<PriceListRow> ReadRows(string fileName, Stream file)
    {
        // Polimorfismo: cada importador sabe leer su formato y todos devuelven las mismas filas.
        var importer = _importers.FirstOrDefault(i => i.CanRead(fileName))
            ?? throw new DomainValidationException(
                "Ese formato no se puede importar. Guardá la lista como .xlsx o .csv.");
        var rows = importer.Read(file);

        return rows.Count switch
        {
            0 => throw new DomainValidationException("La lista no tiene ninguna fila con datos."),
            > MaxRows => throw new DomainValidationException($"La lista supera las {MaxRows} filas. Dividila en partes."),
            _ => rows
        };
    }

    /// <summary>Valida cada fila y busca su producto, sin modificar nada.</summary>
    private async Task<List<RowChange>> Analyze(int supplierId, List<PriceListRow> rows)
    {
        // Se trae todo junto: una consulta por fila sería muy lento en listas largas.
        var linksByCode = (await _productSupplierRepository.GetBySupplier(supplierId))
            .ToDictionary(ps => ps.SupplierCode);
        var linksByProduct = linksByCode.Values.ToDictionary(ps => ps.ProductId);
        var productsByCode = (await _productRepository.GetByInternalCodes(
                rows.Select(row => row.InternalCode).Where(code => code != "").Distinct().ToList()))
            .ToDictionary(product => product.InternalCode);
        var withPreferred = (await _productSupplierRepository.GetProductIdsWithPreferred(
                productsByCode.Values.Select(product => product.Id).ToList()))
            .ToHashSet();

        var usedCodes = new Dictionary<string, int>();
        var usedProducts = new Dictionary<int, int>();

        return rows.ConvertAll(row =>
        {
            var change = new RowChange(row);
            var error = ValidateData(row, change);

            if (error is null && !usedCodes.TryAdd(row.SupplierCode, row.RowNumber))
                error = $"El código ya aparece en la fila {usedCodes[row.SupplierCode]}.";

            if (error is not null)
                return change.Reject(error);

            var product = productsByCode.GetValueOrDefault(row.InternalCode);

            if (linksByCode.TryGetValue(row.SupplierCode, out var link))
            {
                if (product is not null && product.Id != link.ProductId)
                    return change.Reject($"El código del proveedor ya corresponde a {link.Product!.Name}.");

                change.Link = link;
                change.Product = link.Product!;
                change.SetsSalePrice = link.IsPreferred;
            }
            else if (row.InternalCode == "")
            {
                return change.Skip("Ningún producto usa este código. Para vincularlo, agregá su código interno.");
            }
            else if (product is null)
            {
                return change.Reject($"No existe ningún producto con el código interno {row.InternalCode}.");
            }
            else if (linksByProduct.TryGetValue(product.Id, out var otherLink))
            {
                return change.Reject(
                    $"{product.Name} ya tiene el código {otherLink.SupplierCode} con este proveedor.");
            }
            else
            {
                change.Product = product;
                change.SetsSalePrice = !withPreferred.Contains(product.Id);
            }

            if (!usedProducts.TryAdd(change.Product.Id, row.RowNumber))
                return change.Reject($"{change.Product.Name} ya aparece en la fila {usedProducts[change.Product.Id]}.");

            if (!change.Product.IsActive)
                return change.Skip("El producto está desactivado.");

            if (change.Link is { IsActive: false })
                return change.Skip("Este proveedor se quitó del producto. Volvé a cargarle el costo a mano.");

            change.Status = change.Link switch
            {
                null => ImportRowStatus.New,
                _ when change.Link.Cost == change.Cost && change.Link.Currency == change.Currency =>
                    ImportRowStatus.Unchanged,
                _ => ImportRowStatus.Updated
            };
            return change;
        });
    }

    /// <returns>El problema encontrado, o null si los datos sirven.</returns>
    private static string? ValidateData(PriceListRow row, RowChange change)
    {
        if (row.SupplierCode == "")
            return "Falta el código del proveedor.";

        if (row.SupplierCode.Length > MaxCodeLength)
            return $"El código del proveedor admite hasta {MaxCodeLength} caracteres.";

        if (row.Cost is null)
            return row.CostText == "" ? "Falta el costo." : $"El costo \"{row.CostText}\" no es un número.";

        change.Cost = SalePriceCalculator.RoundMoney(row.Cost.Value);
        if (change.Cost is <= 0 or > MaxCost)
            return "El costo tiene que ser mayor que cero y menor que mil millones.";

        var currency = ParseCurrency(row.Currency);
        if (currency is null)
            return $"La moneda \"{row.Currency}\" no es válida. Usá ARS o USD.";

        change.Currency = currency.Value;
        return null;
    }

    private static Currency? ParseCurrency(string text) => text.ToUpperInvariant() switch
    {
        "" or "ARS" or "$" or "AR$" or "PESO" or "PESOS" => Currency.ARS,
        "USD" or "U$S" or "US$" or "U$D" or "DOLAR" or "DÓLAR" or "DOLARES" or "DÓLARES" => Currency.USD,
        _ => null
    };

    private void CalculateSalePrice(RowChange change, ExchangeRateResponse? exchangeRate)
    {
        if (!change.HasEffect)
            return;

        change.NewSalePrice = change.Product!.SalePrice;
        if (!change.SetsSalePrice)
            return;

        try
        {
            change.NewSalePrice = _calculator.Calculate(
                change.Product, change.Cost, change.NeedsExchangeRate ? exchangeRate : null);
        }
        catch (DomainValidationException exception)
        {
            change.Reject(exception.Message);
        }
    }

    private void Apply(
        RowChange change, int supplierId, ExchangeRateResponse? exchangeRate, int userId, string reason)
    {
        if (!change.HasEffect)
            return;

        var product = change.Product!;

        if (change.Link is null)
        {
            var link = new ProductSupplier(
                product.Id, supplierId, change.Row.SupplierCode, change.Cost, change.Currency);
            if (change.SetsSalePrice)
                link.MarkAsPreferred();

            _productSupplierRepository.Add(link);
            _priceHistoryRepository.Add(link.RegisterInitialCost(userId, ChangeSource.Import, reason));
        }
        else
        {
            _priceHistoryRepository.Add(
                change.Link.UpdateCost(change.Cost, change.Currency, userId, ChangeSource.Import, reason)!);
        }

        if (change.NewSalePrice != product.SalePrice)
        {
            _priceHistoryRepository.Add(product.UpdateSalePrice(
                change.NewSalePrice!.Value,
                userId,
                ChangeSource.Import,
                reason,
                change.NeedsExchangeRate ? exchangeRate!.Rate : null)!);
        }
    }

    private static ImportRowResponse ToResponse(RowChange change)
    {
        var hasProduct = change.Product is not null;
        var isValid = change.Status is not (ImportRowStatus.Error or ImportRowStatus.Skipped);

        return new ImportRowResponse
        {
            RowNumber = change.Row.RowNumber,
            SupplierCode = change.Row.SupplierCode,
            Status = change.Status,
            Message = change.Message,
            ProductName = change.Product?.Name,
            PreviousCost = change.Link?.Cost,
            PreviousCurrency = change.Link?.Currency,
            NewCost = isValid ? change.Cost : null,
            Currency = isValid ? change.Currency : null,
            CostChangePercent = isValid && change.Link is not null && change.Link.Currency == change.Currency
                ? Math.Round((change.Cost / change.Link.Cost - 1) * 100, 1)
                : null,
            PreviousSalePrice = hasProduct ? change.Product!.SalePrice : null,
            NewSalePrice = change.NewSalePrice
        };
    }

    private async Task<Supplier> FindActiveSupplier(int id)
    {
        var supplier = await _supplierRepository.Get(id) ?? throw new EntityNotFoundException("el proveedor", id);

        return supplier.IsActive
            ? supplier
            : throw new DomainValidationException($"El proveedor {supplier.BusinessName} está desactivado.");
    }

    /// <summary>Lo que se va a hacer con una fila.</summary>
    private sealed class RowChange(PriceListRow row)
    {
        public PriceListRow Row { get; } = row;
        public ImportRowStatus Status { get; set; }
        public string? Message { get; private set; }
        public Product? Product { get; set; }

        /// <summary>Null si el producto todavía no tiene este proveedor.</summary>
        public ProductSupplier? Link { get; set; }

        public decimal Cost { get; set; }
        public Currency Currency { get; set; }

        /// <summary>El proveedor es, o va a ser, el preferido del producto.</summary>
        public bool SetsSalePrice { get; set; }

        public decimal? NewSalePrice { get; set; }

        public bool HasEffect => Status is ImportRowStatus.Updated or ImportRowStatus.New;

        public bool NeedsExchangeRate =>
            HasEffect && SetsSalePrice && SalePriceCalculator.NeedsExchangeRate(Product!, Currency);

        public RowChange Reject(string message)
        {
            (Status, Message, NewSalePrice) = (ImportRowStatus.Error, message, null);
            return this;
        }

        public RowChange Skip(string message)
        {
            (Status, Message) = (ImportRowStatus.Skipped, message);
            return this;
        }
    }
}
