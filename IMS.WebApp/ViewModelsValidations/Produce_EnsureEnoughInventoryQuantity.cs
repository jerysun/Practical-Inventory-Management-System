using System.ComponentModel.DataAnnotations;
using IMS.WebApp.ViewModels;

namespace IMS.WebApp.ViewModelsValidations;

public class Produce_EnsureEnoughInventoryQuantity : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (validationContext.ObjectInstance is ProduceViewModel produceViewModel)
        {
            if (produceViewModel.Product is { ProductInventories: not null })
            {
                foreach (var pi in produceViewModel.Product.ProductInventories)
                {
                    if (pi.Inventory is not null &&
                        pi.InventoryQuantity * produceViewModel.QuantityToProduce > pi.Inventory.Quantity)
                    {
                        return new ValidationResult(
                            $"The inventory {pi.Inventory.InventoryName} is not enough to produce {produceViewModel.QuantityToProduce} products",
                            [validationContext.MemberName!]);
                    }
                }
            }
        }

        return ValidationResult.Success;
    }
}