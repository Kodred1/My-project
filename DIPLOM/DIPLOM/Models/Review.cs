using System;

namespace DIPLOM.Models;

public class Review
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; }
    public double Rating { get; set; }
    public string Text { get; set; }
    public DateTime Date { get; set; }

    // 📢 ВОТ ЭТО СВОЙСТВО ОБЯЗАТЕЛЬНО ДОЛЖНО БЫТЬ ЗДЕСЬ!
    public string AdminAnswer { get; set; }


}