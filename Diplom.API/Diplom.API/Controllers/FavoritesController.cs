using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Diplom.API.Data;
using Diplom.API.Models;

namespace Diplom.API.Controllers;

[Route("api/favorites")]
[ApiController]
public class FavoritesController : ControllerBase
{
    private readonly AppDbContext _context;

    public FavoritesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetFavorites(int userId)
    {
        var favorites = await (from f in _context.Favorites
                               where f.UserId == userId
                               join p in _context.Products on f.ProductId equals p.Id
                               select new
                               {
                                   Id = f.Id,
                                   UserId = f.UserId,
                                   ProductId = f.ProductId,
                                   Name = p.Name,
                                   Price = p.Price,
                                   Image = p.Image
                               }).ToListAsync();

        return Ok(favorites);
    }

    [HttpPost]
    public async Task<IActionResult> AddFavorite([FromBody] Favorite fav)
    {
        _context.Favorites.Add(fav);
        await _context.SaveChangesAsync();
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveFavorite(int id)
    {
        var fav = await _context.Favorites.FindAsync(id);
        if (fav != null)
        {
            _context.Favorites.Remove(fav);
            await _context.SaveChangesAsync();
        }
        return Ok();
    }

    [HttpGet("check")]
    public async Task<IActionResult> Check(int userId, int productId)
    {
        bool exists = await _context.Favorites.AnyAsync(f => f.UserId == userId && f.ProductId == productId);
        return Ok(exists);
    }
}