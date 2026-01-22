using System.ComponentModel.DataAnnotations;
using IMS.CoreBusiness.Validations;

namespace IMS.CoreBusiness;

public class Product
{
    public int ProductId { get; set; }

    [Required]
    [StringLength(150)]
    public string ProductName { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
    public int Quantity { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }

    [ProductEnsurePriceIsGreaterThanInventoriesCost]
    public List<ProductInventory> ProductInventories { get; set; } = [];

    public void AddInventory(Inventory inventory)
    {
        if (!ProductInventories.Any(x =>
                x.Inventory is not null &&
                x.Inventory.InventoryName.Equals(inventory.InventoryName)))
        {
            ProductInventories.Add(new ProductInventory
            {
                InventoryId = inventory.InventoryId,
                Inventory = inventory,
                InventoryQuantity = 1,
                ProductId = ProductId,
                Product = this
            });
        }
    }

    public void RemoveInventory(ProductInventory productInventory)
    {
        ProductInventories.Remove(productInventory);
    }
}