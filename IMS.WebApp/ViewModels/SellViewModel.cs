using System.ComponentModel.DataAnnotations;
using IMS.CoreBusiness;
using IMS.WebApp.ViewModelsValidations;

namespace IMS.WebApp.ViewModels;

public class SellViewModel
{
    [Required]
    public string SalesOrderNumber { get; set; } = string.Empty;
    [Range(minimum: 1, maximum: int.MaxValue, ErrorMessage = "You have to select a product.")]
    public int ProductId { get; set; }
    [Range(minimum: 1, maximum: int.MaxValue, ErrorMessage = "Quantity has to be greater or equal to 1.")]
    [Sell_EnsureEnoughQuantity]
    public int QuantityToSell { get; set; } = 0;
    [Range(minimum: 0, maximum: int.MaxValue, ErrorMessage = "UnitPrice has to be greater or equal to 0.")]
    public decimal UnitPrice { get; set; } = 0;
    public Product? Product { get; set; }
}