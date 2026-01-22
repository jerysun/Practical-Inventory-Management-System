using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Plugins.EFCoreSqlServer;

public class InventoryEFCoreRepository : IInventoryRepository
{
    private readonly IDbContextFactory<IMSContext> _contextFactory;

    public InventoryEFCoreRepository(IDbContextFactory<IMSContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IEnumerable<Inventory>?> GetInventoriesByNameAsync(string name)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        var inventories = await db.Inventories
            .Where(i => i.InventoryName.ToLower().IndexOf(name.ToLower()) >= 0)
            .ToListAsync();
        return inventories;
    }

    public async Task AddInventoryAsync(Inventory inventory)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        db.Inventories.Add(inventory);
        await db.SaveChangesAsync();
    }

    public async Task UpdateInventoryAsync(Inventory inventory)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        var inv = await db.Inventories.FindAsync(inventory.InventoryId);
        if (inv != null)
        {
            inv.InventoryName = inventory.InventoryName;
            inv.Quantity = inventory.Quantity;
            inv.Price = inventory.Price;
            await db.SaveChangesAsync();
        }
    }

    public async Task<Inventory?> GetInventoryByIdAsync(int inventoryId)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        var inv = await db.Inventories.FindAsync(inventoryId);
        return inv;
    }

    public async Task DeleteInventoryByIdAsync(int inventoryId)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        var inv = await db.Inventories.FindAsync(inventoryId);
        if (inv is not null)
        {
            db.Inventories.Remove(inv);
            await db.SaveChangesAsync();
        }
    }
}