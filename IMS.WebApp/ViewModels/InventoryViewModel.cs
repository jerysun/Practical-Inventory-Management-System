using System.ComponentModel.DataAnnotations;

namespace IMS.CoreBusiness;//沿袭旧的以免对项目改动太多!

public class InventoryViewModel
{
    public int InventoryId { get; set; }

    [Required]
    [StringLength(150)]
    public string InventoryName { get; set; } = string.Empty;

    [Range(0, int.MaxValue, ErrorMessage = "Quantity must be greater than 0.")]
    public int Quantity { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Price must be greater than 0.")]
    public decimal Price { get; set; }
}