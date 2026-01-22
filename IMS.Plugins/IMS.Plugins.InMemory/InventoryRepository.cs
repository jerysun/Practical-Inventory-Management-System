using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.Plugins.InMemory;

public class InventoryRepository : IInventoryRepository
{
    private readonly List<Inventory> _inventories;
    public InventoryRepository()
    {
        _inventories =
        [
            new Inventory() { InventoryId = 1, InventoryName = "Bike Seat", Quantity = 10, Price = 2 },
            new Inventory() { InventoryId = 2, InventoryName = "Bike Body", Quantity = 10, Price = 15 },
            new Inventory() { InventoryId = 3, InventoryName = "Bike Wheels", Quantity = 20, Price = 8 },
            new Inventory() { InventoryId = 4, InventoryName = "Bike Pedals", Quantity = 20, Price = 1 }
        ];
    }

    public async Task<IEnumerable<Inventory>> GetInventoriesByNameAsync(string name)
    {
        if (string.IsNullOrEmpty(name)) return await Task.FromResult(_inventories);
        return _inventories.Where(x => x.InventoryName.Contains(name, StringComparison.OrdinalIgnoreCase));
    }

    public Task AddInventoryAsync(Inventory inventory)
    {
        if (_inventories.Any(x => x.InventoryName.Equals(inventory.InventoryName, StringComparison.OrdinalIgnoreCase)))
        {
            return Task.CompletedTask;
        }

        int maxId = _inventories.Max(x => x.InventoryId);
        inventory.InventoryId = maxId + 1;
        _inventories.Add(inventory);
        return Task.CompletedTask;
    }

    public Task UpdateInventoryAsync(Inventory inventory)
    {
        if (_inventories.Any(x =>
                x.InventoryId != inventory.InventoryId &&
                x.InventoryName.Equals(inventory.InventoryName, StringComparison.OrdinalIgnoreCase)))
        return Task.CompletedTask;

        var inv = _inventories.Find(x => x.InventoryId == inventory.InventoryId);
        if (inv == null) return Task.CompletedTask;

        inv.InventoryName = inventory.InventoryName;
        inv.Quantity = inventory.Quantity;
        inv.Price = inventory.Price;
        return Task.CompletedTask;
    }

    public Task<Inventory?> GetInventoryByIdAsync(int inventoryId)
    {
        var inventory = _inventories.Find(x => x.InventoryId == inventoryId);
        return Task.FromResult(inventory);
    }

    public Task DeleteInventoryByIdAsync(int inventoryId)
    {
        var inv = _inventories.Find(x => x.InventoryId == inventoryId);
        if (inv is not null)
        {
            _inventories.Remove(inv);
        }
        return Task.CompletedTask;
    }
}