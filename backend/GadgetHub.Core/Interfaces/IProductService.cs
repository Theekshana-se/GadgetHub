using GadgetHub.Core.Entities;

namespace GadgetHub.Core.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(Guid id);
}
