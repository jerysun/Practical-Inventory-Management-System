using System.ComponentModel.DataAnnotations;

namespace IMS.CoreBusiness.Validations;

public class ProductEnsurePriceIsGreaterThanInventoriesCost : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (validationContext.ObjectInstance is Product product)
        {
            if (!ValidatePricing(product))
                return new ValidationResult($"The product's price is less than the inventories cost: {TotalInventoriesCost(product):c}!", new List<string> {validationContext.MemberName!});
        }
        return ValidationResult.Success;
    }

    private decimal TotalInventoriesCost(Product? product)
    {
        if (product == null) return 0;
        return product.ProductInventories.Sum(x => x.Inventory?.Price * x.InventoryQuantity ?? 0);
    }

    private bool ValidatePricing(Product? product)
    {
        if (product == null || product.ProductInventories.Count <= 0) return true;
        if (TotalInventoriesCost(product) > product.Price) return false;
        return true;
    }
}