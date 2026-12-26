using Domain.Entities;
using Domain.Enums;
using Infrastructure;

namespace Infrastructure.Tests.Helpers;

/// <summary>Crea registros con datos únicos, para que los tests no choquen entre sí.</summary>
public static class TestData
{
    private static int _counter;

    private static int Next() => Interlocked.Increment(ref _counter);

    public static async Task<User> CreateUser(FrescuraHogarDbContext dbContext)
    {
        var n = Next();
        var user = new User($"user{n}", $"user{n}@test.com", "hash", Role.Employee);
        dbContext.Add(user);
        await dbContext.SaveChangesAsync();
        return user;
    }

    public static async Task<Product> CreateProduct(
        FrescuraHogarDbContext dbContext, string name = "Lavandina 1L", decimal stock = 0)
    {
        var n = Next();
        var category = new Category($"Categoría {n}");
        dbContext.Add(category);
        await dbContext.SaveChangesAsync();

        var product = new Product($"COD-{n}", name, category.Id, "unidad");
        dbContext.Add(product);

        if (stock > 0)
        {
            var user = await CreateUser(dbContext);
            dbContext.Add(product.RegisterEntry(stock, user.Id));
        }

        await dbContext.SaveChangesAsync();
        return product;
    }

    public static async Task<Supplier> CreateSupplier(FrescuraHogarDbContext dbContext)
    {
        var n = Next();
        var supplier = new Supplier($"Mayorista {n}", $"30{n:D9}");
        dbContext.Add(supplier);
        await dbContext.SaveChangesAsync();
        return supplier;
    }
}
