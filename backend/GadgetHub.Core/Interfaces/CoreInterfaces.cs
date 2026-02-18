using GadgetHub.Core.Entities;

namespace GadgetHub.Core.Interfaces;

public interface IDistributorGateway
{
    Task<List<Quote>> GetQuotesAsync(Guid productId, int quantity);
    Task<bool> PlaceOrderAsync(Order order, string distributorName);
}

public interface IOrderRepository
{
    Task<Order> CreateOrderAsync(Order order);
    Task<Order?> GetOrderAsync(Guid id);
    Task<List<Order>> GetAllOrdersAsync();
    Task UpdateOrderAsync(Order order);
}
