using GadgetHub.Core.Entities;
using GadgetHub.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GadgetHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DistributorsController : ControllerBase
{
    private readonly IDistributorGateway _distributorGateway;

    public DistributorsController(IDistributorGateway distributorGateway)
    {
        _distributorGateway = distributorGateway;
    }

    /// <summary>
    /// Gets quotes from all connected distributors for a specific product.
    /// This endpoint demonstrates the Service-Oriented Computing (SOC) aspect,
    /// showing how the system aggregates data from multiple external services.
    /// </summary>
    /// <param name="productId">The ID of the product.</param>
    /// <param name="quantity">The quantity required (default 1).</param>
    /// <returns>A list of quotes from different distributors.</returns>
    [HttpGet("quote")]
    public async Task<ActionResult<List<Quote>>> GetQuotes(Guid productId, int quantity = 1)
    {
        if (quantity <= 0) return BadRequest("Quantity must be greater than zero.");

        var quotes = await _distributorGateway.GetQuotesAsync(productId, quantity);
        return Ok(quotes);
    }
}
