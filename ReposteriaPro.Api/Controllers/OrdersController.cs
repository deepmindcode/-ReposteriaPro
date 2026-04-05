using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReposteriaPro.Domain.Entities.Orders;
using ReposteriaPro.Domain.Enums;
using ReposteriaPro.Infrastructure.Database;

namespace ReposteriaPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderEntity>>> GetOrders()
    {
        return await _context.Orders.ToListAsync();
    }

    // GET: api/orders/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<OrderEntity>> GetOrder(Guid id)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order == null)
        {
            return NotFound();
        }

        return order;
    }

    // GET: api/orders/status/{status}
    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<OrderEntity>>> GetOrdersByStatus(int status)
    {
        return await _context.Orders
            .Where(o => (int)o.Status == status)
            .ToListAsync();
    }

    // POST: api/orders
    [HttpPost]
    public async Task<ActionResult<OrderEntity>> CreateOrder(OrderEntity order)
    {
        order.Id = Guid.NewGuid();
        order.CreatedAt = DateTime.UtcNow;

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
    }

    // PUT: api/orders/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOrder(Guid id, OrderEntity order)
    {
        if (id != order.Id)
        {
            return BadRequest();
        }

        order.UpdatedAt = DateTime.UtcNow;
        _context.Entry(order).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await OrderExists(id))
            {
                return NotFound();
            }
            throw;
        }

        return NoContent();
    }

    // PATCH: api/orders/{id}/status
    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(Guid id, [FromBody] int status)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        order.Status = (OrderStatus)status;
        order.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/orders/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOrder(Guid id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order == null)
        {
            return NotFound();
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> OrderExists(Guid id)
    {
        return await _context.Orders.AnyAsync(e => e.Id == id);
    }
}
