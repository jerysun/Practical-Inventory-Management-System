using System.ComponentModel.DataAnnotations;

namespace IMS.WebApp.ViewModels;

public class PurchaseViewModel
{
    [Required]
    public string PONumber { get; set; } = string.Empty;
    [Range(minimum:1, maximum:int.MaxValue, ErrorMessage = "You have to select an inventory to purchase!")]
    public int InventoryId { get; set; }
    [Range(minimum:1, maximum:int.MaxValue, ErrorMessage = "Quantity has to be greater or equal to 1.")]
    public int QuantityToPurchase { get; set; }
    public decimal InventoryPrice { get; set; }

}