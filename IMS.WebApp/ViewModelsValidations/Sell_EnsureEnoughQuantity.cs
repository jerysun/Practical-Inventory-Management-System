using System.ComponentModel.DataAnnotations;
using IMS.WebApp.ViewModels;

namespace IMS.WebApp.ViewModelsValidations;

public class Sell_EnsureEnoughQuantity: ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (validationContext.ObjectInstance is SellViewModel sellViewModel)
        {
            if (sellViewModel.Product is not null)
            {
                if (sellViewModel.Product.Quantity < sellViewModel.QuantityToSell)
                {
                    return new ValidationResult($"There isn't enough product: only {sellViewModel.Product.Quantity} in the warehouse.", [validationContext.MemberName!]);
                }
            }
        }

        return ValidationResult.Success;
    }
}