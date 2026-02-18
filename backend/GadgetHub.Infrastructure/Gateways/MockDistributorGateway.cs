using GadgetHub.Core.Entities;
using GadgetHub.Core.Interfaces;

namespace GadgetHub.Infrastructure.Gateways;

public class MockDistributorGateway : IDistributorGateway
{
    private readonly Random _random = new();
    private readonly string[] _distributors = { "TechWorld", "ElectroCom", "Gadget Central" };

    public async Task<List<Quote>> GetQuotesAsync(Guid productId, int quantity)
    {
        var quotes = new List<Quote>();

        // Simulate parallel calls to 3 distributors
        var tasks = _distributors.Select(async distributor =>
        {
            // Simulate network latency (100ms - 500ms)
            await Task.Delay(_random.Next(100, 500));

            // Randomize availability and price
            bool isAvailable = _random.NextDouble() > 0.1; // 90% chance available
            decimal basePrice = 800m + _random.Next(0, 200); // Price between 800 and 1000
            
            return new Quote
            {
                DistributorName = distributor,
                ProductId = productId,
                Price = basePrice * quantity,
                DeliveryDays = _random.Next(2, 7),
                IsAvailable = isAvailable
            };
        });

        var results = await Task.WhenAll(tasks);
        return results.Where(q => q.IsAvailable).ToList();
    }

    public async Task<bool> PlaceOrderAsync(Order order, string distributorName)
    {
        await Task.Delay(300); // Simulate API call
        return true; 
    }
}
