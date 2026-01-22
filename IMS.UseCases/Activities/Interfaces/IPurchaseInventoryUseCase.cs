using IMS.CoreBusiness;

namespace IMS.UseCases.Activities.Interfaces;

public interface IPurchaseInventoryUseCase
{
    Task ExecuteAsync(string poNmber, Inventory inventory, int quantity, string doneBy);
}