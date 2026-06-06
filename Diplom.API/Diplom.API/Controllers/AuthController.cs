using Diplom.API.Data;
using Diplom.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diplom.API.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;

    public AuthController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto request)
    {
        var user = await _context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Login == request.Login && u.Password == request.Password);

        if (user == null)
            return Unauthorized("Неверный логин или пароль");

        return Ok(user);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] User user)
    {
        if (user.RoleId == 0)
        {
            user.RoleId = 2; // Client
        }

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        await _context.Entry(user).Reference(u => u.Role).LoadAsync();

        return Ok(user);
    }

    [HttpGet("check/{login}")]
    public async Task<IActionResult> CheckLogin(string login)
    {
        bool exists = await _context.Users.AnyAsync(u => u.Login == login);
        return Ok(exists);
    }

    // ==========================================
    // 📢 МЕТОДЫ ДЛЯ АДМИНКИ
    // ==========================================

    // 1. Получить всех пользователей
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _context.Users
            .Include(u => u.Role)
            .OrderByDescending(u => u.CreatedAt)
            .ToListAsync();
        return Ok(users);
    }

    // 2. Изменить роль пользователя (Админ/Клиент)
    [HttpPut("users/{id}/role")]
    public async Task<IActionResult> UpdateUserRole(int id, [FromQuery] int roleId)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound("Пользователь не найден");

        user.RoleId = roleId;
        await _context.SaveChangesAsync();
        return Ok();
    }

    // 3. Удалить пользователя (Бан)
    [HttpDelete("users/{id}")]
    public async Task<IActionResult> DeleteUser(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound("Пользователь не найден");

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return Ok();
    }
}

public class LoginDto
{
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}