using Microsoft.Extensions.Logging.Abstractions;
using TrainingApp.Common;
using TrainingApp.Entities;
using TrainingApp.Services;

namespace TrainingApp.Tests;

public class ProductServiceTests
{
    private static ProductService CreateService(TrainingApp.Data.AppDbContext db) =>
        new(db, NullLogger<ProductService>.Instance);

    [Fact]
    public async Task Create_ValidProduct_IsSaved()
    {
        using var db = await TestDb.CreateSeededAsync();
        int categoryId = db.ProductCategories.First().ProductCategoryID;
        var service = CreateService(db);
        int before = db.Products.Count();

        await service.CreateAsync(new Product { ProductName = "  USB Cable  ", Price = 2.5m, Quantity = 30, ProductCategoryID = categoryId });

        Assert.Equal(before + 1, db.Products.Count());
        Assert.True(db.Products.Any(p => p.ProductName == "USB Cable")); // name was trimmed
    }

    [Fact]
    public async Task Create_DuplicateName_Throws()
    {
        using var db = await TestDb.CreateSeededAsync();
        int categoryId = db.ProductCategories.First().ProductCategoryID;
        var service = CreateService(db);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.CreateAsync(new Product { ProductName = "Stapler", Price = 1m, Quantity = 1, ProductCategoryID = categoryId }));
    }

    [Fact]
    public async Task Create_UnknownCategory_Throws()
    {
        using var db = await TestDb.CreateSeededAsync();
        var service = CreateService(db);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.CreateAsync(new Product { ProductName = "Ghost Item", Price = 1m, Quantity = 1, ProductCategoryID = 9999 }));
    }

    [Fact]
    public async Task Create_NegativePrice_Throws()
    {
        using var db = await TestDb.CreateSeededAsync();
        int categoryId = db.ProductCategories.First().ProductCategoryID;
        var service = CreateService(db);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.CreateAsync(new Product { ProductName = "Bad Price", Price = -5m, Quantity = 1, ProductCategoryID = categoryId }));
    }

    [Fact]
    public async Task Delete_MissingProduct_Throws()
    {
        using var db = await TestDb.CreateSeededAsync();
        var service = CreateService(db);

        await Assert.ThrowsAsync<BusinessRuleException>(() => service.DeleteAsync(9999));
    }
}
