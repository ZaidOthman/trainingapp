using Microsoft.EntityFrameworkCore;
using TrainingApp.Common;
using TrainingApp.Data;
using TrainingApp.Entities;

namespace TrainingApp.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;
    private readonly ILogger<ProductService> _logger;

    public ProductService(AppDbContext db, ILogger<ProductService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<List<Product>> GetAllAsync()
    {
        return await _db.Products
            .AsNoTracking()
            .Include(p => p.ProductCategory)
            .OrderBy(p => p.ProductName)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _db.Products
            .Include(p => p.ProductCategory)
            .FirstOrDefaultAsync(p => p.ProductID == id);
    }

    public async Task<List<ProductCategory>> GetCategoriesAsync()
    {
        return await _db.ProductCategories
            .AsNoTracking()
            .OrderBy(c => c.CategoryName)
            .ToListAsync();
    }

    public async Task CreateAsync(Product product)
    {
        await ValidateAsync(product);
        _db.Products.Add(product);
        await SaveHelper.SaveAsync(_db, _logger, "The product could not be saved.");
    }

    public async Task UpdateAsync(Product product)
    {
        await ValidateAsync(product);

        if (_db.Entry(product).State == EntityState.Detached)
        {
            _db.Products.Update(product);
        }

        await SaveHelper.SaveAsync(_db, _logger, "The product could not be updated.");
    }

    public async Task DeleteAsync(int id)
    {
        Product? product = await _db.Products.FindAsync(id);
        if (product is null)
        {
            throw new BusinessRuleException("The product no longer exists.");
        }

        _db.Products.Remove(product);
        await SaveHelper.SaveAsync(_db, _logger, "The product could not be deleted.");
    }

    private async Task ValidateAsync(Product product)
    {
        product.ProductName = product.ProductName.Trim();

        bool nameTaken = await _db.Products.AnyAsync(p =>
            p.ProductName == product.ProductName && p.ProductID != product.ProductID);
        if (nameTaken)
        {
            throw new BusinessRuleException("A product with this name already exists.");
        }

        bool categoryExists = await _db.ProductCategories.AnyAsync(c =>
            c.ProductCategoryID == product.ProductCategoryID);
        if (!categoryExists)
        {
            throw new BusinessRuleException("The selected category does not exist.");
        }

        if (product.Price < 0 || product.Quantity < 0)
        {
            throw new BusinessRuleException("Price and quantity cannot be negative.");
        }
    }
}
