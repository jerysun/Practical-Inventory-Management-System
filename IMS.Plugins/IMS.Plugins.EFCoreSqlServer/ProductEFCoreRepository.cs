using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Plugins.EFCoreSqlServer;

public class ProductEFCoreRepository : IProductRepository
{
    private readonly IDbContextFactory<IMSContext> _contextFactory;

    public ProductEFCoreRepository(IDbContextFactory<IMSContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IEnumerable<Product>> GetProductsByNameAsync(string name)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        var prod = await db.Products.AsNoTracking()
            .Where(p => p.ProductName.ToLower().IndexOf(name.ToLower()) >= 0).ToListAsync();
        return prod;
    }

    public async Task AddProductAsync(Product product)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        db.Products.Add(product);
        FlagInventoryUnchanged(product, db);
        await db.SaveChangesAsync();
    }

    public async Task UpdateProductAsync(Product product)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        var prod = await db.Products
            .Include(p => p.ProductInventories)
            .FirstOrDefaultAsync(p => p.ProductId == product.ProductId);

        if (prod is not null)
        {
            prod.ProductName = product.ProductName;
            prod.Quantity = product.Quantity;
            prod.Price = product.Price;
            prod.ProductInventories = product.ProductInventories;
            FlagInventoryUnchanged(product, db);
            await db.SaveChangesAsync();
        }
    }

    public async Task<Product?> GetProductByIdAsync(int productId)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        var prod = await db.Products
            .Include(p => p.ProductInventories)
            .ThenInclude(pi => pi.Inventory)
            .FirstOrDefaultAsync(p => p.ProductId == productId);
        return prod;
    }

    public async Task DeleteProductByIdAsync(int productId)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        var prod = await db.Products.FindAsync(productId);
        if (prod is not null)
        {
            db.Products.Remove(prod);
            await db.SaveChangesAsync();
        }
    }

    private void FlagInventoryUnchanged(Product product, IMSContext db)
    {
        if (product.ProductInventories is not null && product.ProductInventories.Count > 0)
        {
            foreach (var prodInv in product.ProductInventories)
            {
                if (prodInv.Inventory is not null)
                {
                    db.Entry(prodInv.Inventory).State = EntityState.Unchanged;
                }
            }
        }
    }
}