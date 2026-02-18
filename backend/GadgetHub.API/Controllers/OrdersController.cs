using GadgetHub.Application.Services;
using GadgetHub.Core.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GadgetHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// Places a new order and finds the best quotes from distributors.
    /// </summary>
    /// <param name="request">The order details including customer name and items.</param>
    /// <returns>The created order with status and assigned distributor.</returns>
    /// <response code="200">Order placed successfully.</response>
    /// <response code="400">If stock is unavailable or request is invalid.</response>
    [HttpPost]
    [ProducesResponseType(typeof(OrderResponse), 200)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<OrderResponse>> PlaceOrder([FromBody] CreateOrderRequest request)
    {
        var response = await _orderService.PlaceOrderAsync(request);
        if (response.Status == "Failed")
            return BadRequest(response); // Or 400 with detail
            
        return Ok(response);
    }

    /// <summary>
    /// Retrieves a list of all placed orders.
    /// </summary>
    /// <returns>A list of orders.</returns>
    [HttpGet]
    public async Task<ActionResult<List<Order>>> GetAllOrders()
    {
        // For demonstration purposes
        return Ok(await _orderService.GetAllOrdersAsync());
    }
}
