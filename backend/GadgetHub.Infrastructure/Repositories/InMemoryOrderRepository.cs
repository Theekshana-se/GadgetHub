using GadgetHub.Core.Entities;
using GadgetHub.Core.Interfaces;

namespace GadgetHub.Infrastructure.Repositories;

public class InMemoryOrderRepository : IOrderRepository
{
    private static readonly List<Order> _orders = new();

    public Task<Order> CreateOrderAsync(Order order)
    {
        _orders.Add(order);
        return Task.FromResult(order);
    }

    public Task<Order?> GetOrderAsync(Guid id)
    {
        var order = _orders.FirstOrDefault(o => o.Id == id);
        return Task.FromResult(order);
    }

    public Task<List<Order>> GetAllOrdersAsync()
    {
        return Task.FromResult(_orders);
    }

    public Task UpdateOrderAsync(Order order)
    {
        var existing = _orders.FirstOrDefault(o => o.Id == order.Id);
        if (existing != null)
        {
            _orders.Remove(existing);
            _orders.Add(order);
        }
        return Task.CompletedTask;
    }
}
