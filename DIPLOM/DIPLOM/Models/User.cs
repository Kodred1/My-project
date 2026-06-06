using System;

namespace DIPLOM.Models;

public class User
{
    public int Id { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }

    // Строгая привязка к БД
    public int RoleId { get; set; }
    public Role Role { get; set; }

    public DateTime CreatedAt { get; set; }

    // Интерфейс сам понимает, админ это или нет
    public bool IsAdmin => Role?.Name == "Admin";


}