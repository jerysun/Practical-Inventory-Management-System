using IMS.CoreBusiness;
using IMS.UseCases.Activities.Interfaces;
using IMS.UseCases.PluginInterfaces;

namespace IMS.UseCases.Activities;

public class ProduceProductUseCase : IProduceProductUseCase
{
    private readonly IProductTransactionRepository _productTransactionRepository;
    private readonly IProductRepository _productRepository;

    public ProduceProductUseCase(IProductTransactionRepository productTransactionRepository, IProductRepository productRepository)
    {
        _productTransactionRepository = productTransactionRepository;
        _productRepository = productRepository;
    }

    public async Task ExecuteAsync(string productionNumber, Product product, int quantity, string doneBy)
    {   //The following 3 should be executed together as a transaction!
        //add transaction record
        //decrease the quantity inventories
        await _productTransactionRepository.ProduceAsync(productionNumber, product, quantity, doneBy);

        //increase the quantity of the product
        product.Quantity += quantity;
        await _productRepository.UpdateProductAsync(product);
    }
}