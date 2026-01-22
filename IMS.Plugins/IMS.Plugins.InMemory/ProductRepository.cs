using IMS.CoreBusiness;
using IMS.UseCases.PluginInterfaces;

namespace IMS.Plugins.InMemory;

public class ProductRepository : IProductRepository
{
    private readonly List<Product> _products;
    private readonly IInventoryRepository _inventoryRepository;
    public ProductRepository(IInventoryRepository inventoryRepository)
    {
        _inventoryRepository = inventoryRepository;
        _products =
        [
            new Product() { ProductId = 1, ProductName = "Bike", Quantity = 10, Price = 150 },
            new Product() { ProductId = 2, ProductName = "Car", Quantity = 10, Price = 25000 },
        ];
    }

    public async Task<IEnumerable<Product>> GetProductsByNameAsync(string name)
    {
        if (string.IsNullOrEmpty(name)) return await Task.FromResult(_products);
        return _products.Where(x => x.ProductName.Contains(name, StringComparison.OrdinalIgnoreCase));
    }

    public Task AddProductAsync(Product product)
    {
        if (_products.Any(x => x.ProductName.Equals(product.ProductName, StringComparison.OrdinalIgnoreCase)))
        {
            return Task.CompletedTask;
        }

        int maxId = _products.Max(x => x.ProductId);
        product.ProductId = maxId + 1;
        _products.Add(product);
        return Task.CompletedTask;
    }

    public Task UpdateProductAsync(Product product)
    {
        //To prevent different products from having the same name
        if (_products.Any(x =>
                x.ProductId != product.ProductId &&
                x.ProductName.ToLower() == product.ProductName.ToLower()))
        return Task.CompletedTask;

        var prod = _products.Find(x => x.ProductId == product.ProductId);
        if (prod == null) return Task.CompletedTask;

        prod.ProductName = product.ProductName;
        prod.Quantity = product.Quantity;
        prod.Price = product.Price;
        prod.ProductInventories = product.ProductInventories;
        return Task.CompletedTask;
    }

    public async Task<Product?> GetProductByIdAsync(int productId)
    {
        var prod = _products.Find(x => x.ProductId == productId);
        Product newProd = null;
        if (prod is not null)
        {
            newProd = new Product();
            newProd.ProductId = prod.ProductId;
            newProd.ProductName = prod.ProductName;
            newProd.Price = prod.Price;
            newProd.Quantity = prod.Quantity;
            newProd.ProductInventories = [];
            if (prod.ProductInventories.Count > 0)
            {
                foreach (var prodInv in prod.ProductInventories)
                {
                    var newProdInv = new ProductInventory
                    {
                        InventoryId = prodInv.InventoryId,
                        Inventory =  new Inventory(),
                        InventoryQuantity = prodInv.InventoryQuantity,
                        ProductId = prodInv.ProductId,
                        Product = prod
                    };
                    if (prodInv.Inventory is not null)
                    {
                        var inv = await _inventoryRepository.GetInventoryByIdAsync(prodInv.Inventory.InventoryId);
                        if (inv is not null)
                        {
                            newProdInv.Inventory.InventoryId = inv.InventoryId;
                            newProdInv.Inventory.InventoryName = inv.InventoryName;
                            newProdInv.Inventory.Price = inv.Price;
                            newProdInv.Inventory.Quantity = inv.Quantity;
                        }
                    }
                    newProd.ProductInventories.Add(newProdInv);
                }
            }
        }

        return newProd;
    }

    public Task DeleteProductByIdAsync(int productId)
    {
        var inv = _products.Find(x => x.ProductId == productId);
        if (inv is not null)
        {
            _products.Remove(inv);
        }
        return Task.CompletedTask;
    }
}