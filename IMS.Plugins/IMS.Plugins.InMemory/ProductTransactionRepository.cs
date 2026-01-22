using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.Plugins.InMemory;

public class ProductTransactionRepository : IProductTransactionRepository
{
    private readonly IProductRepository _productRepository;
    private readonly IInventoryTransactionRepository _inventoryTransactionRepository;
    private readonly IInventoryRepository _inventoryRepository;
    private readonly List<ProductTransaction> _productTransactions = [];

    public ProductTransactionRepository(IProductRepository productRepository,
        IInventoryTransactionRepository inventoryTransactionRepository,
        IInventoryRepository inventoryRepository)
    {
        _productRepository = productRepository;
        _inventoryTransactionRepository = inventoryTransactionRepository;
        _inventoryRepository = inventoryRepository;
    }

    public async Task ProduceAsync(string productionNumber, Product product, int quantity, string doneBy)
    {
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
        _productTransactions.Add(new ProductTransaction
        {
            ProductionNumber =  productionNumber,
            ProductId = product.ProductId,
            QuantityBefore = product.Quantity,
            ActivityType = ProductTransactionType.ProduceProduct,
            QuantityAfter = product.Quantity + quantity,
            TransactionDate =  DateTime.Now,
            DoneBy = doneBy
        });
    }

    public Task SellProductAsync(string salesOrderNumber, Product product, int quantity, decimal unitPrice,
        string doneBy)
    {
        _productTransactions.Add(new ProductTransaction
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

        return Task.CompletedTask;
    }

    public async Task<IEnumerable<ProductTransaction>> GetProductTransactionsAsync(string productName, DateTime? dateFrom, DateTime? dateTo,
        ProductTransactionType? transactionType)
    {
        //Teacher said "They're already in memory due to our using In-Memory DB. When
        //switching to SQL Server, we'll address it in more efficient way"
        var products = (await _productRepository.GetProductsByNameAsync(string.Empty)).ToList();

        var query = from pt in _productTransactions
            join prd in products
                on pt.ProductId equals prd.ProductId
            where (string.IsNullOrWhiteSpace(productName) ||
                   prd.ProductName.ToLower().IndexOf(productName.ToLower()) >= 0)
                  && (!dateFrom.HasValue || pt.TransactionDate >= dateFrom.Value.Date)
                  && (!dateTo.HasValue || pt.TransactionDate <= dateTo.Value.Date)
                  && (!transactionType.HasValue || pt.ActivityType == transactionType)
            select new ProductTransaction
            {
                Product = prd,
                ProductTransactionId = pt.ProductTransactionId,
                SONumber = pt.SONumber,
                ProductId = pt.ProductId,
                QuantityBefore = pt.QuantityBefore,
                ActivityType = pt.ActivityType,
                QuantityAfter = pt.QuantityAfter,
                TransactionDate = pt.TransactionDate,
                DoneBy = pt.DoneBy,
                UnitPrice = pt.UnitPrice
            };
        return query;
    }
}