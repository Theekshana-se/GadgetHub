using GadgetHub.Core.Entities;
using GadgetHub.Core.Interfaces;

namespace GadgetHub.Application.Services;

public class CreateOrderRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}

public class OrderResponse
{
    public Guid OrderId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string AssignedDistributor { get; set; } = string.Empty;
}

public interface IOrderService
{
    Task<OrderResponse> PlaceOrderAsync(CreateOrderRequest request);
    Task<List<Order>> GetAllOrdersAsync(); // For verification
}

public class OrderService : IOrderService
{
    private readonly IDistributorGateway _distributorGateway;
    private readonly IOrderRepository _orderRepository;

    public OrderService(IDistributorGateway distributorGateway, IOrderRepository orderRepository)
    {
        _distributorGateway = distributorGateway;
        _orderRepository = orderRepository;
    }

    public async Task<List<Order>> GetAllOrdersAsync()
    {
        return await _orderRepository.GetAllOrdersAsync();
    }

    public async Task<OrderResponse> PlaceOrderAsync(CreateOrderRequest request)
    {
        var order = new Order
        {
            CustomerName = request.CustomerName,
            Status = "Processing",
            Items = new List<OrderItem>()
        };

        decimal totalOrderPrice = 0;
        var fulfillmentSummary = new List<string>();

        foreach (var item in request.Items)
        {
            if (item.Quantity <= 0)
            {
                 return new OrderResponse { Message = $"Quantity for Product {item.ProductId} must be greater than zero.", Status = "Failed" };
            }

            // 1. Get Quotes from all distributors
            var quotes = await _distributorGateway.GetQuotesAsync(item.ProductId, item.Quantity);

            if (!quotes.Any())
            {
                return new OrderResponse { Message = $"No stock available for Product {item.ProductId}", Status = "Failed" };
            }

            // 2. Select Best Quote (Lowest Price)
            var bestQuote = quotes.OrderBy(q => q.Price).First();

            order.Items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = bestQuote.Price / item.Quantity 
            });

            totalOrderPrice += bestQuote.Price;
            fulfillmentSummary.Add(bestQuote.DistributorName);

            // 3. Place order with distributor (Simulation)
            await _distributorGateway.PlaceOrderAsync(order, bestQuote.DistributorName);
        }

        order.TotalAmount = totalOrderPrice;
        order.SelectedDistributor = string.Join(", ", fulfillmentSummary.Distinct());
        order.Status = "Confirmed";
        order.EstimatedDeliveryDate = DateTime.UtcNow.AddDays(3); // Simplified

        await _orderRepository.CreateOrderAsync(order);

        return new OrderResponse
        {
            OrderId = order.Id,
            Status = "Confirmed",
            TotalAmount = order.TotalAmount,
            AssignedDistributor = order.SelectedDistributor,
            Message = "Order placed successfully!"
        };
    }
}
