using Diplom.API.Data;
using Diplom.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
// Убедись, что тут подключена папка с твоими моделями, например:
// using Diplom.API.Models; 

namespace Diplom.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var products = await _db.Products
            .Include(p => p.Category)
            .Include(p => p.Reviews) // 📢 Подтягиваем отзывы для расчета рейтинга
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.Image,
                CategoryId = p.CategoryId, // 📢 ВЕРНУЛИ ID КАТЕГОРИИ ДЛЯ ПОХОЖИХ ТОВАРОВ
                Category = p.Category.Name,
                p.Quantity,
                // Считаем средний рейтинг прямо на сервере
                Rating = p.Reviews.Any() ? Math.Round(p.Reviews.Average(r => (double)r.Rating), 1) : 0.0,
                ReviewsCount = p.Reviews.Count()
            })
            .ToListAsync();

        return Ok(products);
    }

    // ==========================================
    // 📢 НОВЫЙ МЕТОД ДЛЯ ДОБАВЛЕНИЯ ТОВАРА АДМИНОМ
    // ==========================================
    [HttpPost]
    public async Task<IActionResult> AddProduct([FromBody] Product product)
    {
        if (product == null)
            return BadRequest("Пустые данные");

        try
        {
            // Сохраняем товар в базу
            _db.Products.Add(product);
            await _db.SaveChangesAsync();

            return Ok(product);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Внутренняя ошибка сервера: {ex.Message}");
        }
    }
}