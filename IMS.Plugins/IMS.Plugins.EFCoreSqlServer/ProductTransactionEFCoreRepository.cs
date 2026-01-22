using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;
using Microsoft.EntityFrameworkCore;

namespace IMS.Plugins.EFCoreSqlServer;

public class ProductTransactionEFCoreRepository : IProductTransactionRepository
{
    private readonly IDbContextFactory<IMSContext> _contextFactory;
    private readonly IProductRepository _productRepository;
    private readonly IInventoryTransactionRepository _inventoryTransactionRepository;
    private readonly IInventoryRepository _inventoryRepository;

    public ProductTransactionEFCoreRepository(IDbContextFactory<IMSContext> contextFactory,
        IProductRepository productRepository,
        IInventoryTransactionRepository inventoryTransactionRepository,
        IInventoryRepository inventoryRepository)
    {
        _contextFactory = contextFactory;
        _productRepository = productRepository;
        _inventoryTransactionRepository = inventoryTransactionRepository;
        _inventoryRepository = inventoryRepository;
    }

    public async Task ProduceAsync(string productionNumber, Product product, int quantity, string doneBy)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        var prod = await _productRepository.GetProductByIdAsync(product.ProductId);
        if (prod is not null && prod?.ProductInventories is not null & prod?.ProductInventories?.Count > 0)
        {
            //add inventory transaction
            foreach (var pi in product.ProductInventories)
            {
                if (pi.Inventory is not null)
                {
                    _inventoryTransactionRepository.ProduceAsync(productionNumber,
                        pi.Inventory,
                        pi.InventoryQuantity * quantity,
                        doneBy,
                        -1);

                    //decrease the inventories
                    var inv = await _inventoryRepository.GetInventoryByIdAsync(pi.InventoryId);
                    if (inv is not null)
                    {
                        inv.Quantity -= pi.InventoryQuantity * quantity;
                        await _inventoryRepository.UpdateInventoryAsync(inv);
                    }
                }
            }
        }

        //add product transaction
        db.ProductTransactions.Add(new ProductTransaction
        {
            ProductionNumber =  productionNumber,
            ProductId = product.ProductId,
            QuantityBefore = product.Quantity,
            ActivityType = ProductTransactionType.ProduceProduct,
            QuantityAfter = product.Quantity + quantity,
            TransactionDate =  DateTime.Now,
            DoneBy = doneBy
        });
        await db.SaveChangesAsync();
    }

    public async Task SellProductAsync(string salesOrderNumber, Product product, int quantity, decimal unitPrice,
        string doneBy)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();
        db.ProductTransactions.Add(new ProductTransaction
        {
            ActivityType = ProductTransactionType.SellProduct,
            SONumber = salesOrderNumber,
            ProductId = product.ProductId,
            QuantityBefore = product.Quantity,
            QuantityAfter = product.Quantity - quantity,
            TransactionDate = DateTime.Now,
            DoneBy = doneBy,
            UnitPrice = unitPrice
        });

        await db.SaveChangesAsync();
    }

    public async Task<IEnumerable<ProductTransaction>> GetProductTransactionsAsync(string productName, DateTime? dateFrom, DateTime? dateTo,
        ProductTransactionType? transactionType)
    {
        await using var db = await _contextFactory.CreateDbContextAsync();

        var query = from pt in db.ProductTransactions
            join prd in db.Products
                on pt.ProductId equals prd.ProductId
            where (string.IsNullOrWhiteSpace(productName) ||
                   prd.ProductName.ToLower().IndexOf(productName.ToLower()) >= 0)
                  && (!dateFrom.HasValue || pt.TransactionDate >= dateFrom.Value.Date)
                  && (!dateTo.HasValue || pt.TransactionDate <= dateTo.Value.Date)
                  && (!transactionType.HasValue || pt.ActivityType == transactionType)
            select pt;

        return await query.Include(pt => pt.Product).ToListAsync();
    }
}