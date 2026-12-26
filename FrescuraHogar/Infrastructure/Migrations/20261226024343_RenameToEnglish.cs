using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <summary>
    /// Pasa a inglés los nombres de la base y los valores de los enums, sin borrar datos.
    /// Está escrita a mano: la que genera EF borra las tablas y las vuelve a crear vacías.
    /// </summary>
    public partial class RenameToEnglish : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(name: "Categorias", newName: "Categories");
            migrationBuilder.RenameTable(name: "Productos", newName: "Products");
            migrationBuilder.RenameTable(name: "Proveedores", newName: "Suppliers");
            migrationBuilder.RenameTable(name: "ProductoProveedor", newName: "ProductSuppliers");
            migrationBuilder.RenameTable(name: "HistorialPrecios", newName: "PriceHistory");
            migrationBuilder.RenameTable(name: "MovimientosStock", newName: "StockMovements");
            migrationBuilder.RenameTable(name: "Usuarios", newName: "Users");
            migrationBuilder.RenameColumn(name: "Nombre", table: "Categories", newName: "Name");
            migrationBuilder.RenameColumn(name: "Descripcion", table: "Categories", newName: "Description");
            migrationBuilder.RenameColumn(name: "FechaCreacion", table: "Categories", newName: "CreatedAt");
            migrationBuilder.RenameColumn(name: "FechaModificacion", table: "Categories", newName: "UpdatedAt");
            migrationBuilder.RenameColumn(name: "Activo", table: "Categories", newName: "IsActive");
            migrationBuilder.RenameColumn(name: "RazonSocial", table: "Suppliers", newName: "BusinessName");
            migrationBuilder.RenameColumn(name: "Telefono", table: "Suppliers", newName: "Phone");
            migrationBuilder.RenameColumn(name: "FechaCreacion", table: "Suppliers", newName: "CreatedAt");
            migrationBuilder.RenameColumn(name: "FechaModificacion", table: "Suppliers", newName: "UpdatedAt");
            migrationBuilder.RenameColumn(name: "Activo", table: "Suppliers", newName: "IsActive");
            migrationBuilder.RenameColumn(name: "NombreUsuario", table: "Users", newName: "Username");
            migrationBuilder.RenameColumn(name: "Rol", table: "Users", newName: "Role");
            migrationBuilder.RenameColumn(name: "FechaCreacion", table: "Users", newName: "CreatedAt");
            migrationBuilder.RenameColumn(name: "FechaModificacion", table: "Users", newName: "UpdatedAt");
            migrationBuilder.RenameColumn(name: "Activo", table: "Users", newName: "IsActive");
            migrationBuilder.RenameColumn(name: "CodigoInterno", table: "Products", newName: "InternalCode");
            migrationBuilder.RenameColumn(name: "CodigoBarras", table: "Products", newName: "Barcode");
            migrationBuilder.RenameColumn(name: "Nombre", table: "Products", newName: "Name");
            migrationBuilder.RenameColumn(name: "UnidadMedida", table: "Products", newName: "UnitOfMeasure");
            migrationBuilder.RenameColumn(name: "CategoriaId", table: "Products", newName: "CategoryId");
            migrationBuilder.RenameColumn(name: "PrecioVenta", table: "Products", newName: "SalePrice");
            migrationBuilder.RenameColumn(name: "EstrategiaPrecio", table: "Products", newName: "PricingStrategy");
            migrationBuilder.RenameColumn(name: "ValorEstrategia", table: "Products", newName: "StrategyValue");
            migrationBuilder.RenameColumn(name: "StockActual", table: "Products", newName: "CurrentStock");
            migrationBuilder.RenameColumn(name: "StockMinimo", table: "Products", newName: "MinimumStock");
            migrationBuilder.RenameColumn(name: "FechaCreacion", table: "Products", newName: "CreatedAt");
            migrationBuilder.RenameColumn(name: "FechaModificacion", table: "Products", newName: "UpdatedAt");
            migrationBuilder.RenameColumn(name: "Activo", table: "Products", newName: "IsActive");
            migrationBuilder.RenameColumn(name: "ProductoId", table: "StockMovements", newName: "ProductId");
            migrationBuilder.RenameColumn(name: "UsuarioId", table: "StockMovements", newName: "UserId");
            migrationBuilder.RenameColumn(name: "ProveedorId", table: "StockMovements", newName: "SupplierId");
            migrationBuilder.RenameColumn(name: "Tipo", table: "StockMovements", newName: "Type");
            migrationBuilder.RenameColumn(name: "Cantidad", table: "StockMovements", newName: "Quantity");
            migrationBuilder.RenameColumn(name: "StockResultante", table: "StockMovements", newName: "ResultingStock");
            migrationBuilder.RenameColumn(name: "Motivo", table: "StockMovements", newName: "Reason");
            migrationBuilder.RenameColumn(name: "FechaCreacion", table: "StockMovements", newName: "CreatedAt");
            migrationBuilder.RenameColumn(name: "ProductoId", table: "ProductSuppliers", newName: "ProductId");
            migrationBuilder.RenameColumn(name: "ProveedorId", table: "ProductSuppliers", newName: "SupplierId");
            migrationBuilder.RenameColumn(name: "CodigoProveedor", table: "ProductSuppliers", newName: "SupplierCode");
            migrationBuilder.RenameColumn(name: "PrecioCosto", table: "ProductSuppliers", newName: "Cost");
            migrationBuilder.RenameColumn(name: "Moneda", table: "ProductSuppliers", newName: "Currency");
            migrationBuilder.RenameColumn(name: "EsPreferido", table: "ProductSuppliers", newName: "IsPreferred");
            migrationBuilder.RenameColumn(name: "FechaCreacion", table: "ProductSuppliers", newName: "CreatedAt");
            migrationBuilder.RenameColumn(name: "FechaModificacion", table: "ProductSuppliers", newName: "UpdatedAt");
            migrationBuilder.RenameColumn(name: "Activo", table: "ProductSuppliers", newName: "IsActive");
            migrationBuilder.RenameColumn(name: "ProductoId", table: "PriceHistory", newName: "ProductId");
            migrationBuilder.RenameColumn(name: "ProductoProveedorId", table: "PriceHistory", newName: "ProductSupplierId");
            migrationBuilder.RenameColumn(name: "UsuarioId", table: "PriceHistory", newName: "UserId");
            migrationBuilder.RenameColumn(name: "TipoPrecio", table: "PriceHistory", newName: "PriceType");
            migrationBuilder.RenameColumn(name: "PrecioAnterior", table: "PriceHistory", newName: "PreviousPrice");
            migrationBuilder.RenameColumn(name: "MonedaAnterior", table: "PriceHistory", newName: "PreviousCurrency");
            migrationBuilder.RenameColumn(name: "PrecioNuevo", table: "PriceHistory", newName: "NewPrice");
            migrationBuilder.RenameColumn(name: "Moneda", table: "PriceHistory", newName: "Currency");
            migrationBuilder.RenameColumn(name: "CotizacionUsada", table: "PriceHistory", newName: "ExchangeRateUsed");
            migrationBuilder.RenameColumn(name: "Origen", table: "PriceHistory", newName: "Source");
            migrationBuilder.RenameColumn(name: "Motivo", table: "PriceHistory", newName: "Reason");
            migrationBuilder.RenameColumn(name: "FechaCreacion", table: "PriceHistory", newName: "CreatedAt");
            migrationBuilder.RenameIndex(name: "IX_Categorias_Nombre", table: "Categories", newName: "IX_Categories_Name");
            migrationBuilder.RenameIndex(name: "IX_HistorialPrecios_ProductoId_FechaCreacion", table: "PriceHistory", newName: "IX_PriceHistory_ProductId_CreatedAt");
            migrationBuilder.RenameIndex(name: "IX_HistorialPrecios_ProductoProveedorId", table: "PriceHistory", newName: "IX_PriceHistory_ProductSupplierId");
            migrationBuilder.RenameIndex(name: "IX_HistorialPrecios_UsuarioId", table: "PriceHistory", newName: "IX_PriceHistory_UserId");
            migrationBuilder.RenameIndex(name: "IX_MovimientosStock_ProductoId_FechaCreacion", table: "StockMovements", newName: "IX_StockMovements_ProductId_CreatedAt");
            migrationBuilder.RenameIndex(name: "IX_MovimientosStock_ProveedorId", table: "StockMovements", newName: "IX_StockMovements_SupplierId");
            migrationBuilder.RenameIndex(name: "IX_MovimientosStock_UsuarioId", table: "StockMovements", newName: "IX_StockMovements_UserId");
            migrationBuilder.RenameIndex(name: "IX_ProductoProveedor_Preferido", table: "ProductSuppliers", newName: "IX_ProductSuppliers_Preferred");
            migrationBuilder.RenameIndex(name: "IX_ProductoProveedor_ProductoId_ProveedorId", table: "ProductSuppliers", newName: "IX_ProductSuppliers_ProductId_SupplierId");
            migrationBuilder.RenameIndex(name: "IX_ProductoProveedor_ProveedorId_CodigoProveedor", table: "ProductSuppliers", newName: "IX_ProductSuppliers_SupplierId_SupplierCode");
            migrationBuilder.RenameIndex(name: "IX_Productos_CategoriaId", table: "Products", newName: "IX_Products_CategoryId");
            migrationBuilder.RenameIndex(name: "IX_Productos_CodigoBarras", table: "Products", newName: "IX_Products_Barcode");
            migrationBuilder.RenameIndex(name: "IX_Productos_CodigoInterno", table: "Products", newName: "IX_Products_InternalCode");
            migrationBuilder.RenameIndex(name: "IX_Productos_Nombre", table: "Products", newName: "IX_Products_Name");
            migrationBuilder.RenameIndex(name: "IX_Proveedores_Cuit", table: "Suppliers", newName: "IX_Suppliers_Cuit");
            migrationBuilder.RenameIndex(name: "IX_Usuarios_Email", table: "Users", newName: "IX_Users_Email");
            RenameConstraint(migrationBuilder, "Categories", "PK_Categorias", "PK_Categories");
            RenameConstraint(migrationBuilder, "Suppliers", "PK_Proveedores", "PK_Suppliers");
            RenameConstraint(migrationBuilder, "Users", "PK_Usuarios", "PK_Users");
            RenameConstraint(migrationBuilder, "Products", "PK_Productos", "PK_Products");
            RenameConstraint(migrationBuilder, "Products", "CK_Productos_PrecioVenta", "CK_Products_SalePrice");
            RenameConstraint(migrationBuilder, "Products", "CK_Productos_StockActual", "CK_Products_CurrentStock");
            RenameConstraint(migrationBuilder, "Products", "CK_Productos_StockMinimo", "CK_Products_MinimumStock");
            RenameConstraint(migrationBuilder, "Products", "CK_Productos_ValorEstrategia", "CK_Products_StrategyValue");
            RenameConstraint(migrationBuilder, "Products", "FK_Productos_Categorias_CategoriaId", "FK_Products_Categories_CategoryId");
            RenameConstraint(migrationBuilder, "StockMovements", "PK_MovimientosStock", "PK_StockMovements");
            RenameConstraint(migrationBuilder, "StockMovements", "CK_MovimientosStock_Cantidad", "CK_StockMovements_Quantity");
            RenameConstraint(migrationBuilder, "StockMovements", "CK_MovimientosStock_StockResultante", "CK_StockMovements_ResultingStock");
            RenameConstraint(migrationBuilder, "StockMovements", "FK_MovimientosStock_Productos_ProductoId", "FK_StockMovements_Products_ProductId");
            RenameConstraint(migrationBuilder, "StockMovements", "FK_MovimientosStock_Proveedores_ProveedorId", "FK_StockMovements_Suppliers_SupplierId");
            RenameConstraint(migrationBuilder, "StockMovements", "FK_MovimientosStock_Usuarios_UsuarioId", "FK_StockMovements_Users_UserId");
            RenameConstraint(migrationBuilder, "ProductSuppliers", "PK_ProductoProveedor", "PK_ProductSuppliers");
            RenameConstraint(migrationBuilder, "ProductSuppliers", "CK_ProductoProveedor_PrecioCosto", "CK_ProductSuppliers_Cost");
            RenameConstraint(migrationBuilder, "ProductSuppliers", "FK_ProductoProveedor_Productos_ProductoId", "FK_ProductSuppliers_Products_ProductId");
            RenameConstraint(migrationBuilder, "ProductSuppliers", "FK_ProductoProveedor_Proveedores_ProveedorId", "FK_ProductSuppliers_Suppliers_SupplierId");
            RenameConstraint(migrationBuilder, "PriceHistory", "PK_HistorialPrecios", "PK_PriceHistory");
            RenameConstraint(migrationBuilder, "PriceHistory", "CK_HistorialPrecios_PrecioNuevo", "CK_PriceHistory_NewPrice");
            RenameConstraint(migrationBuilder, "PriceHistory", "FK_HistorialPrecios_ProductoProveedor_ProductoProveedorId", "FK_PriceHistory_ProductSuppliers_ProductSupplierId");
            RenameConstraint(migrationBuilder, "PriceHistory", "FK_HistorialPrecios_Productos_ProductoId", "FK_PriceHistory_Products_ProductId");
            RenameConstraint(migrationBuilder, "PriceHistory", "FK_HistorialPrecios_Usuarios_UsuarioId", "FK_PriceHistory_Users_UserId");
            RenameSequence(migrationBuilder, "Categorias_Id_seq", "Categories_Id_seq");
            RenameSequence(migrationBuilder, "Productos_Id_seq", "Products_Id_seq");
            RenameSequence(migrationBuilder, "Proveedores_Id_seq", "Suppliers_Id_seq");
            RenameSequence(migrationBuilder, "ProductoProveedor_Id_seq", "ProductSuppliers_Id_seq");
            RenameSequence(migrationBuilder, "HistorialPrecios_Id_seq", "PriceHistory_Id_seq");
            RenameSequence(migrationBuilder, "MovimientosStock_Id_seq", "StockMovements_Id_seq");
            RenameSequence(migrationBuilder, "Usuarios_Id_seq", "Users_Id_seq");
            UpdateValue(migrationBuilder, "Users", "Role", "Empleado", "Employee");
            UpdateValue(migrationBuilder, "StockMovements", "Type", "Entrada", "Entry");
            UpdateValue(migrationBuilder, "StockMovements", "Type", "Salida", "Exit");
            UpdateValue(migrationBuilder, "StockMovements", "Type", "AjustePositivo", "PositiveAdjustment");
            UpdateValue(migrationBuilder, "StockMovements", "Type", "AjusteNegativo", "NegativeAdjustment");
            UpdateValue(migrationBuilder, "PriceHistory", "PriceType", "Costo", "Cost");
            UpdateValue(migrationBuilder, "PriceHistory", "PriceType", "Venta", "Sale");
            UpdateValue(migrationBuilder, "PriceHistory", "Source", "Importacion", "Import");
            UpdateValue(migrationBuilder, "Products", "PricingStrategy", "MargenPorcentual", "PercentageMargin");
            UpdateValue(migrationBuilder, "Products", "PricingStrategy", "MontoFijo", "FixedAmount");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            UpdateValue(migrationBuilder, "Products", "PricingStrategy", "FixedAmount", "MontoFijo");
            UpdateValue(migrationBuilder, "Products", "PricingStrategy", "PercentageMargin", "MargenPorcentual");
            UpdateValue(migrationBuilder, "PriceHistory", "Source", "Import", "Importacion");
            UpdateValue(migrationBuilder, "PriceHistory", "PriceType", "Sale", "Venta");
            UpdateValue(migrationBuilder, "PriceHistory", "PriceType", "Cost", "Costo");
            UpdateValue(migrationBuilder, "StockMovements", "Type", "NegativeAdjustment", "AjusteNegativo");
            UpdateValue(migrationBuilder, "StockMovements", "Type", "PositiveAdjustment", "AjustePositivo");
            UpdateValue(migrationBuilder, "StockMovements", "Type", "Exit", "Salida");
            UpdateValue(migrationBuilder, "StockMovements", "Type", "Entry", "Entrada");
            UpdateValue(migrationBuilder, "Users", "Role", "Employee", "Empleado");
            RenameSequence(migrationBuilder, "Users_Id_seq", "Usuarios_Id_seq");
            RenameSequence(migrationBuilder, "StockMovements_Id_seq", "MovimientosStock_Id_seq");
            RenameSequence(migrationBuilder, "PriceHistory_Id_seq", "HistorialPrecios_Id_seq");
            RenameSequence(migrationBuilder, "ProductSuppliers_Id_seq", "ProductoProveedor_Id_seq");
            RenameSequence(migrationBuilder, "Suppliers_Id_seq", "Proveedores_Id_seq");
            RenameSequence(migrationBuilder, "Products_Id_seq", "Productos_Id_seq");
            RenameSequence(migrationBuilder, "Categories_Id_seq", "Categorias_Id_seq");
            RenameConstraint(migrationBuilder, "PriceHistory", "FK_PriceHistory_Users_UserId", "FK_HistorialPrecios_Usuarios_UsuarioId");
            RenameConstraint(migrationBuilder, "PriceHistory", "FK_PriceHistory_Products_ProductId", "FK_HistorialPrecios_Productos_ProductoId");
            RenameConstraint(migrationBuilder, "PriceHistory", "FK_PriceHistory_ProductSuppliers_ProductSupplierId", "FK_HistorialPrecios_ProductoProveedor_ProductoProveedorId");
            RenameConstraint(migrationBuilder, "PriceHistory", "CK_PriceHistory_NewPrice", "CK_HistorialPrecios_PrecioNuevo");
            RenameConstraint(migrationBuilder, "PriceHistory", "PK_PriceHistory", "PK_HistorialPrecios");
            RenameConstraint(migrationBuilder, "ProductSuppliers", "FK_ProductSuppliers_Suppliers_SupplierId", "FK_ProductoProveedor_Proveedores_ProveedorId");
            RenameConstraint(migrationBuilder, "ProductSuppliers", "FK_ProductSuppliers_Products_ProductId", "FK_ProductoProveedor_Productos_ProductoId");
            RenameConstraint(migrationBuilder, "ProductSuppliers", "CK_ProductSuppliers_Cost", "CK_ProductoProveedor_PrecioCosto");
            RenameConstraint(migrationBuilder, "ProductSuppliers", "PK_ProductSuppliers", "PK_ProductoProveedor");
            RenameConstraint(migrationBuilder, "StockMovements", "FK_StockMovements_Users_UserId", "FK_MovimientosStock_Usuarios_UsuarioId");
            RenameConstraint(migrationBuilder, "StockMovements", "FK_StockMovements_Suppliers_SupplierId", "FK_MovimientosStock_Proveedores_ProveedorId");
            RenameConstraint(migrationBuilder, "StockMovements", "FK_StockMovements_Products_ProductId", "FK_MovimientosStock_Productos_ProductoId");
            RenameConstraint(migrationBuilder, "StockMovements", "CK_StockMovements_ResultingStock", "CK_MovimientosStock_StockResultante");
            RenameConstraint(migrationBuilder, "StockMovements", "CK_StockMovements_Quantity", "CK_MovimientosStock_Cantidad");
            RenameConstraint(migrationBuilder, "StockMovements", "PK_StockMovements", "PK_MovimientosStock");
            RenameConstraint(migrationBuilder, "Products", "FK_Products_Categories_CategoryId", "FK_Productos_Categorias_CategoriaId");
            RenameConstraint(migrationBuilder, "Products", "CK_Products_StrategyValue", "CK_Productos_ValorEstrategia");
            RenameConstraint(migrationBuilder, "Products", "CK_Products_MinimumStock", "CK_Productos_StockMinimo");
            RenameConstraint(migrationBuilder, "Products", "CK_Products_CurrentStock", "CK_Productos_StockActual");
            RenameConstraint(migrationBuilder, "Products", "CK_Products_SalePrice", "CK_Productos_PrecioVenta");
            RenameConstraint(migrationBuilder, "Products", "PK_Products", "PK_Productos");
            RenameConstraint(migrationBuilder, "Users", "PK_Users", "PK_Usuarios");
            RenameConstraint(migrationBuilder, "Suppliers", "PK_Suppliers", "PK_Proveedores");
            RenameConstraint(migrationBuilder, "Categories", "PK_Categories", "PK_Categorias");
            migrationBuilder.RenameIndex(name: "IX_Users_Email", table: "Users", newName: "IX_Usuarios_Email");
            migrationBuilder.RenameIndex(name: "IX_Suppliers_Cuit", table: "Suppliers", newName: "IX_Proveedores_Cuit");
            migrationBuilder.RenameIndex(name: "IX_Products_Name", table: "Products", newName: "IX_Productos_Nombre");
            migrationBuilder.RenameIndex(name: "IX_Products_InternalCode", table: "Products", newName: "IX_Productos_CodigoInterno");
            migrationBuilder.RenameIndex(name: "IX_Products_Barcode", table: "Products", newName: "IX_Productos_CodigoBarras");
            migrationBuilder.RenameIndex(name: "IX_Products_CategoryId", table: "Products", newName: "IX_Productos_CategoriaId");
            migrationBuilder.RenameIndex(name: "IX_ProductSuppliers_SupplierId_SupplierCode", table: "ProductSuppliers", newName: "IX_ProductoProveedor_ProveedorId_CodigoProveedor");
            migrationBuilder.RenameIndex(name: "IX_ProductSuppliers_ProductId_SupplierId", table: "ProductSuppliers", newName: "IX_ProductoProveedor_ProductoId_ProveedorId");
            migrationBuilder.RenameIndex(name: "IX_ProductSuppliers_Preferred", table: "ProductSuppliers", newName: "IX_ProductoProveedor_Preferido");
            migrationBuilder.RenameIndex(name: "IX_StockMovements_UserId", table: "StockMovements", newName: "IX_MovimientosStock_UsuarioId");
            migrationBuilder.RenameIndex(name: "IX_StockMovements_SupplierId", table: "StockMovements", newName: "IX_MovimientosStock_ProveedorId");
            migrationBuilder.RenameIndex(name: "IX_StockMovements_ProductId_CreatedAt", table: "StockMovements", newName: "IX_MovimientosStock_ProductoId_FechaCreacion");
            migrationBuilder.RenameIndex(name: "IX_PriceHistory_UserId", table: "PriceHistory", newName: "IX_HistorialPrecios_UsuarioId");
            migrationBuilder.RenameIndex(name: "IX_PriceHistory_ProductSupplierId", table: "PriceHistory", newName: "IX_HistorialPrecios_ProductoProveedorId");
            migrationBuilder.RenameIndex(name: "IX_PriceHistory_ProductId_CreatedAt", table: "PriceHistory", newName: "IX_HistorialPrecios_ProductoId_FechaCreacion");
            migrationBuilder.RenameIndex(name: "IX_Categories_Name", table: "Categories", newName: "IX_Categorias_Nombre");
            migrationBuilder.RenameColumn(name: "CreatedAt", table: "PriceHistory", newName: "FechaCreacion");
            migrationBuilder.RenameColumn(name: "Reason", table: "PriceHistory", newName: "Motivo");
            migrationBuilder.RenameColumn(name: "Source", table: "PriceHistory", newName: "Origen");
            migrationBuilder.RenameColumn(name: "ExchangeRateUsed", table: "PriceHistory", newName: "CotizacionUsada");
            migrationBuilder.RenameColumn(name: "Currency", table: "PriceHistory", newName: "Moneda");
            migrationBuilder.RenameColumn(name: "NewPrice", table: "PriceHistory", newName: "PrecioNuevo");
            migrationBuilder.RenameColumn(name: "PreviousCurrency", table: "PriceHistory", newName: "MonedaAnterior");
            migrationBuilder.RenameColumn(name: "PreviousPrice", table: "PriceHistory", newName: "PrecioAnterior");
            migrationBuilder.RenameColumn(name: "PriceType", table: "PriceHistory", newName: "TipoPrecio");
            migrationBuilder.RenameColumn(name: "UserId", table: "PriceHistory", newName: "UsuarioId");
            migrationBuilder.RenameColumn(name: "ProductSupplierId", table: "PriceHistory", newName: "ProductoProveedorId");
            migrationBuilder.RenameColumn(name: "ProductId", table: "PriceHistory", newName: "ProductoId");
            migrationBuilder.RenameColumn(name: "IsActive", table: "ProductSuppliers", newName: "Activo");
            migrationBuilder.RenameColumn(name: "UpdatedAt", table: "ProductSuppliers", newName: "FechaModificacion");
            migrationBuilder.RenameColumn(name: "CreatedAt", table: "ProductSuppliers", newName: "FechaCreacion");
            migrationBuilder.RenameColumn(name: "IsPreferred", table: "ProductSuppliers", newName: "EsPreferido");
            migrationBuilder.RenameColumn(name: "Currency", table: "ProductSuppliers", newName: "Moneda");
            migrationBuilder.RenameColumn(name: "Cost", table: "ProductSuppliers", newName: "PrecioCosto");
            migrationBuilder.RenameColumn(name: "SupplierCode", table: "ProductSuppliers", newName: "CodigoProveedor");
            migrationBuilder.RenameColumn(name: "SupplierId", table: "ProductSuppliers", newName: "ProveedorId");
            migrationBuilder.RenameColumn(name: "ProductId", table: "ProductSuppliers", newName: "ProductoId");
            migrationBuilder.RenameColumn(name: "CreatedAt", table: "StockMovements", newName: "FechaCreacion");
            migrationBuilder.RenameColumn(name: "Reason", table: "StockMovements", newName: "Motivo");
            migrationBuilder.RenameColumn(name: "ResultingStock", table: "StockMovements", newName: "StockResultante");
            migrationBuilder.RenameColumn(name: "Quantity", table: "StockMovements", newName: "Cantidad");
            migrationBuilder.RenameColumn(name: "Type", table: "StockMovements", newName: "Tipo");
            migrationBuilder.RenameColumn(name: "SupplierId", table: "StockMovements", newName: "ProveedorId");
            migrationBuilder.RenameColumn(name: "UserId", table: "StockMovements", newName: "UsuarioId");
            migrationBuilder.RenameColumn(name: "ProductId", table: "StockMovements", newName: "ProductoId");
            migrationBuilder.RenameColumn(name: "IsActive", table: "Products", newName: "Activo");
            migrationBuilder.RenameColumn(name: "UpdatedAt", table: "Products", newName: "FechaModificacion");
            migrationBuilder.RenameColumn(name: "CreatedAt", table: "Products", newName: "FechaCreacion");
            migrationBuilder.RenameColumn(name: "MinimumStock", table: "Products", newName: "StockMinimo");
            migrationBuilder.RenameColumn(name: "CurrentStock", table: "Products", newName: "StockActual");
            migrationBuilder.RenameColumn(name: "StrategyValue", table: "Products", newName: "ValorEstrategia");
            migrationBuilder.RenameColumn(name: "PricingStrategy", table: "Products", newName: "EstrategiaPrecio");
            migrationBuilder.RenameColumn(name: "SalePrice", table: "Products", newName: "PrecioVenta");
            migrationBuilder.RenameColumn(name: "CategoryId", table: "Products", newName: "CategoriaId");
            migrationBuilder.RenameColumn(name: "UnitOfMeasure", table: "Products", newName: "UnidadMedida");
            migrationBuilder.RenameColumn(name: "Name", table: "Products", newName: "Nombre");
            migrationBuilder.RenameColumn(name: "Barcode", table: "Products", newName: "CodigoBarras");
            migrationBuilder.RenameColumn(name: "InternalCode", table: "Products", newName: "CodigoInterno");
            migrationBuilder.RenameColumn(name: "IsActive", table: "Users", newName: "Activo");
            migrationBuilder.RenameColumn(name: "UpdatedAt", table: "Users", newName: "FechaModificacion");
            migrationBuilder.RenameColumn(name: "CreatedAt", table: "Users", newName: "FechaCreacion");
            migrationBuilder.RenameColumn(name: "Role", table: "Users", newName: "Rol");
            migrationBuilder.RenameColumn(name: "Username", table: "Users", newName: "NombreUsuario");
            migrationBuilder.RenameColumn(name: "IsActive", table: "Suppliers", newName: "Activo");
            migrationBuilder.RenameColumn(name: "UpdatedAt", table: "Suppliers", newName: "FechaModificacion");
            migrationBuilder.RenameColumn(name: "CreatedAt", table: "Suppliers", newName: "FechaCreacion");
            migrationBuilder.RenameColumn(name: "Phone", table: "Suppliers", newName: "Telefono");
            migrationBuilder.RenameColumn(name: "BusinessName", table: "Suppliers", newName: "RazonSocial");
            migrationBuilder.RenameColumn(name: "IsActive", table: "Categories", newName: "Activo");
            migrationBuilder.RenameColumn(name: "UpdatedAt", table: "Categories", newName: "FechaModificacion");
            migrationBuilder.RenameColumn(name: "CreatedAt", table: "Categories", newName: "FechaCreacion");
            migrationBuilder.RenameColumn(name: "Description", table: "Categories", newName: "Descripcion");
            migrationBuilder.RenameColumn(name: "Name", table: "Categories", newName: "Nombre");
            migrationBuilder.RenameTable(name: "Users", newName: "Usuarios");
            migrationBuilder.RenameTable(name: "StockMovements", newName: "MovimientosStock");
            migrationBuilder.RenameTable(name: "PriceHistory", newName: "HistorialPrecios");
            migrationBuilder.RenameTable(name: "ProductSuppliers", newName: "ProductoProveedor");
            migrationBuilder.RenameTable(name: "Suppliers", newName: "Proveedores");
            migrationBuilder.RenameTable(name: "Products", newName: "Productos");
            migrationBuilder.RenameTable(name: "Categories", newName: "Categorias");
        }

        private static void RenameConstraint(MigrationBuilder migrationBuilder, string table, string name, string newName)
        {
            migrationBuilder.Sql($"ALTER TABLE \"{table}\" RENAME CONSTRAINT \"{name}\" TO \"{newName}\";");
        }

        private static void RenameSequence(MigrationBuilder migrationBuilder, string name, string newName)
        {
            migrationBuilder.Sql($"ALTER SEQUENCE \"{name}\" RENAME TO \"{newName}\";");
        }

        private static void UpdateValue(MigrationBuilder migrationBuilder, string table, string column, string value, string newValue)
        {
            migrationBuilder.Sql($"UPDATE \"{table}\" SET \"{column}\" = '{newValue}' WHERE \"{column}\" = '{value}';");
        }
    }
}
