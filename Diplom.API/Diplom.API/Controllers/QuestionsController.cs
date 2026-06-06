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
public class QuestionsController : ControllerBase
{
    private readonly AppDbContext _context;
    public QuestionsController(AppDbContext context) => _context = context;

    [HttpGet("product/{productId}")]
    public async Task<IActionResult> GetProductQuestions(int productId, [FromQuery] int userId = 0)
    {
        var questions = await _context.Questions
            .Where(x => x.ProductId == productId)
            .OrderByDescending(x => x.Date)
            .ToListAsync();

        if (userId > 0)
        {
            var userVotes = await _context.QuestionVotes
                .Where(v => v.UserId == userId)
                .ToListAsync();

            foreach (var q in questions)
            {
                var vote = userVotes.FirstOrDefault(v => v.QuestionId == q.Id);
                if (vote != null)
                {
                    q.UserVote = vote.Value;
                }
            }
        }

        return Ok(questions);
    }

    [HttpPost]
    public async Task<IActionResult> AddQuestion([FromBody] Question q)
    {
        q.Date = DateTime.UtcNow;
        _context.Questions.Add(q);
        await _context.SaveChangesAsync();
        return Ok(q);
    }

    [HttpPost("{id}/vote")]
    public async Task<IActionResult> Vote(int id, [FromQuery] int userId, [FromQuery] int value)
    {
        var q = await _context.Questions.FindAsync(id);
        if (q == null) return NotFound();

        var existingVote = await _context.QuestionVotes
            .FirstOrDefaultAsync(v => v.QuestionId == id && v.UserId == userId);

        if (existingVote != null)
        {
            if (existingVote.Value == value) return Ok(q);

            if (existingVote.Value == 1) q.Likes--;
            if (existingVote.Value == -1) q.Dislikes--;

            existingVote.Value = value;
            if (value == 1) q.Likes++;
            if (value == -1) q.Dislikes++;
        }
        else
        {
            _context.QuestionVotes.Add(new QuestionVote { QuestionId = id, UserId = userId, Value = value });
            if (value == 1) q.Likes++;
            if (value == -1) q.Dislikes++;
        }

        await _context.SaveChangesAsync();
        return Ok(q);
    }

    // ==========================================
    // 📢 НОВЫЕ МЕТОДЫ ДЛЯ АДМИНКИ
    // ==========================================

    // Получить все вопросы (сначала те, где нет ответа)
    [HttpGet("all")]
    public async Task<IActionResult> GetAllQuestions()
    {
        var questions = await _context.Questions
            .OrderBy(q => q.AnswerText != null && q.AnswerText != "") // Сначала без ответа
            .ThenByDescending(q => q.Date)
            .ToListAsync();

        return Ok(questions);
    }

    // DTO для безопасной передачи текста (чтобы не было 400 Bad Request)
    public class AnswerDto { public string AnswerText { get; set; } }

    // Ответить на вопрос
    [HttpPut("{id}/answer")]
    public async Task<IActionResult> AnswerQuestion(int id, [FromBody] AnswerDto dto)
    {
        var q = await _context.Questions.FindAsync(id);
        if (q == null) return NotFound("Вопрос не найден");

        q.AnswerText = dto.AnswerText;
        q.AnswerDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return Ok(q);
    }

    // ==========================================
    // 📢 УДАЛЕНИЕ ВОПРОСА
    // ==========================================
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteQuestion(int id, [FromQuery] int reasonId)
    {
        var q = await _context.Questions.FindAsync(id);
        if (q == null) return NotFound("Вопрос не найден");

        // Удаляем вопрос из базы
        _context.Questions.Remove(q);
        await _context.SaveChangesAsync();

        return Ok();
    }
}