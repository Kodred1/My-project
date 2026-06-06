using Diplom.API.Data;
using Diplom.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diplom.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<Order>>> GetUserOrders(int userId)
    {
        var orders = await _context.Orders
            .Include(o => o.OrderItems)
            .Include(o => o.Status) // ТЕПЕРЬ СТАТУС ПОДГРУЖАЕТСЯ КОРРЕКТНО!
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        if (orders == null || !orders.Any())
        {
            return NotFound("Заказы не найдены");
        }

        return Ok(orders);
    }

    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return Ok(order);
    }

    // ==========================================
    // 📢 ПОЛУЧИТЬ ВСЕ ЗАКАЗЫ ДЛЯ АДМИНА
    // ==========================================
    [HttpGet("all")]
    public async Task<IActionResult> GetAllOrders()
    {
        // Исправил _db на _context
        var orders = await _context.Orders
            .Include(o => o.Status)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Product)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();

        return Ok(orders);
    }

    // ==========================================
    // 📢 ОБНОВИТЬ СТАТУС ЗАКАЗА
    // ==========================================
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, [FromQuery] int statusId)
    {
        // Исправил _db на _context
        var order = await _context.Orders.FindAsync(id);
        if (order == null) return NotFound();

        order.StatusId = statusId;
        await _context.SaveChangesAsync();

        return Ok();
    }
}