using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Plugins.EFCoreSqlServer;

public class InventoryTransactionEFCoreRepository : IInventoryTransactionRepository
{
    private readonly IDbContextFactory<IMSContext> _contextFactory;

    public InventoryTransactionEFCoreRepository(IDbContextFactory<IMSContext> contextFactory) =>
        _contextFactory = contextFactory;

    public async Task PurchaseAsync(string poNumber, Inventory inventory, int quantity, string doneBy, decimal price)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        db.InventoryTransactions.Add(new InventoryTransaction
        {
            PONumber =  poNumber,
            InventoryId = inventory.InventoryId,
            QuantityBefore = inventory.Quantity,
            ActivityType = InventoryTransactionType.PurchaseInventory,
            QuantityAfter = inventory.Quantity + quantity,
            TransactionDate =  DateTime.Now,
            DoneBy = doneBy,
            UnitPrice = price
        });
        await db.SaveChangesAsync();
    }

    public async Task ProduceAsync(string productionNumber, Inventory inventory, int quantityToConsume, string doneBy, decimal price)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        db.InventoryTransactions.Add(new InventoryTransaction
        {
            ProductionNumber =  productionNumber,
            InventoryId = inventory.InventoryId,
            QuantityBefore = inventory.Quantity,
            ActivityType = InventoryTransactionType.ProduceProduct,
            QuantityAfter = inventory.Quantity - quantityToConsume,
            TransactionDate =  DateTime.Now,
            DoneBy = doneBy,
            UnitPrice = price
        });
        await db.SaveChangesAsync();
    }

    public async Task<IEnumerable<InventoryTransaction>> GetInventoryTransactionsAsync(string inventoryName, DateTime? dateFrom, DateTime? dateTo,
        InventoryTransactionType? transactionType)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        var query = from it in db.InventoryTransactions
            join inv in db.Inventories
                on it.InventoryId equals inv.InventoryId
            where (string.IsNullOrWhiteSpace(inventoryName) ||
                   inv.InventoryName.ToLower().IndexOf(inventoryName.ToLower()) >= 0)
                   && (!dateFrom.HasValue || it.TransactionDate >= dateFrom.Value.Date)
                   && (!dateTo.HasValue || it.TransactionDate <= dateTo.Value.Date)
                   && (!transactionType.HasValue || it.ActivityType == transactionType)
            select it;

        return await query.Include(it => it.Inventory).ToListAsync();
    }
}