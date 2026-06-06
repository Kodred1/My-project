using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Diplom.API.Data;
using Diplom.API.Models;

namespace Diplom.API.Controllers;

[Route("api/cart")]
[ApiController]
public class CartController : ControllerBase
{
    private readonly AppDbContext _context;

    public CartController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetCart(int userId)
    {
        var cart = await (from c in _context.CartItems
                          where c.UserId == userId
                          join p in _context.Products on c.ProductId equals p.Id
                          select new
                          {
                              Id = c.Id,
                              UserId = c.UserId,
                              ProductId = c.ProductId,
                              Count = c.Count,
                              Name = p.Name,
                              Price = p.Price,
                              Image = p.Image
                          }).ToListAsync();

        return Ok(cart);
    }

    [HttpPost]
    public async Task<IActionResult> AddToCart([FromBody] CartItem item)
    {
        var existingItem = await _context.CartItems
            .FirstOrDefaultAsync(c => c.UserId == item.UserId && c.ProductId == item.ProductId);

        if (existingItem != null)
        {
            existingItem.Count += item.Count;
        }
        else
        {
            _context.CartItems.Add(item);
        }

        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCartItem(int id, [FromBody] CartItem item)
    {
        var existing = await _context.CartItems.FindAsync(id);
        if (existing != null)
        {
            existing.Count = item.Count;
            await _context.SaveChangesAsync();
        }
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveFromCart(int id)
    {
        var item = await _context.CartItems.FindAsync(id);
        if (item != null)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }
        return Ok();
    }

    [HttpDelete("clear/{userId}")]
    public async Task<IActionResult> ClearCart(int userId)
    {
        var items = _context.CartItems.Where(c => c.UserId == userId);
        _context.CartItems.RemoveRange(items);
        await _context.SaveChangesAsync();
        return Ok();
    }
}