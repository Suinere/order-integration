using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Orders.Api.Data;
using Orders.Api.Models;
using Orders.Core;
using Orders.Api.Messaging;

namespace Orders.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrdersDbContext _db;
    private readonly IOrderPublisher _publisher;

    public OrdersController(OrdersDbContext db, IOrderPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    [HttpPost]
    public async Task<ActionResult<Order>> Create(CreateOrderRequest request)
    {
        var order = new Order
        {
            CustomerName = request.CustomerName,
            Amount = request.Amount,
            Currency = request.Currency.ToUpperInvariant()
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        await _publisher.PublishOrderCreatedAsync(
            new OrderCreatedMessage(order.Id, order.CustomerName, order.Amount, order.Currency));

        return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Order>> GetById(Guid id)
    {
        var order = await _db.Orders.FindAsync(id);
        if (order is null) return NotFound();
        return order;
    }

    [HttpGet]
    public async Task<ActionResult<List<Order>>> GetAll()
    {
        return await _db.Orders
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    [HttpPatch("{id:guid}/status")]
public async Task<IActionResult> UpdateStatus(Guid id, UpdateOrderStatusRequest request)
{
    var order = await _db.Orders.FindAsync(id);
    if (order is null) return NotFound();

    if (!order.CanTransitionTo(request.Status))
        return Conflict(new { error = $"{order.Status} durumundan {request.Status} durumuna geçilemez." });

    order.Status = request.Status;
    await _db.SaveChangesAsync();
    return Ok(order);
}
}