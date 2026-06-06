using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Diplom.API.Data;
using Diplom.API.Models;
using System;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace Diplom.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReviewsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetProductReviews(int productId)
    {
        var reviews = await _context.Reviews
            .Where(r => r.ProductId == productId)
            .OrderByDescending(r => r.Date)
            .ToListAsync();
        return Ok(reviews);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserReviews(int userId)
    {
        var reviews = await _context.Reviews
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.Date)
            .ToListAsync();
        return Ok(reviews);
    }

    [HttpGet("user/{userId}/awaiting")]
    public async Task<IActionResult> GetAwaitingReviews(int userId)
    {
        var reviewedProductIds = await _context.Reviews
            .Where(r => r.UserId == userId)
            .Select(r => r.ProductId)
            .ToListAsync();

        var purchasedProductIds = await _context.OrderItems
            .Include(oi => oi.Order)
            .Where(oi => oi.Order.UserId == userId && oi.Order.StatusId == 6)
            .Select(oi => oi.ProductId)
            .Distinct()
            .ToListAsync();

        var awaitingProducts = await _context.Products
            .Where(p => purchasedProductIds.Contains(p.Id) && !reviewedProductIds.Contains(p.Id))
            .ToListAsync();

        return Ok(awaitingProducts);
    }

    [HttpPost]
    public async Task<IActionResult> AddReview([FromBody] Review review)
    {
        if (review == null)
            return BadRequest("Пустой отзыв");

        review.Date = DateTime.UtcNow;

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Отзыв успешно добавлен!" });
    }

    // ==========================================
    // 📢 НОВЫЕ МЕТОДЫ ДЛЯ АДМИНКИ
    // ==========================================

    // 1. Получить все отзывы
    [HttpGet("all")]
    public async Task<IActionResult> GetAllReviews()
    {
        var reviews = await _context.Reviews
            .OrderByDescending(r => r.Date)
            .ToListAsync();
        return Ok(reviews);
    }

    // 2. Удалить плохой отзыв (модерация)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null) return NotFound("Отзыв не найден");

        _context.Reviews.Remove(review);
        await _context.SaveChangesAsync();
        return Ok();
    }

    // Класс для принятия текста ответа (чтобы избежать ошибки 400)
    public class AnswerDto { public string AnswerText { get; set; } }

    // 3. Ответить на отзыв
    [HttpPut("{id}/answer")]
    public async Task<IActionResult> AnswerReview(int id, [FromBody] AnswerDto dto)
    {
        var review = await _context.Reviews.FindAsync(id);
        if (review == null) return NotFound("Отзыв не найден");

        // ⚠️ ВНИМАНИЕ: Если в твоей модели Review поле ответа называется не AdminAnswer, поменяй тут!
        // Например: review.AnswerText = dto.AnswerText;
        review.AdminAnswer = dto.AnswerText;

        await _context.SaveChangesAsync();
        return Ok(review);
    }
}