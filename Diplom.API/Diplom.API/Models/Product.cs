using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Diplom.API.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Image { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public bool IsActive { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    // 📢 ВОТ ОНО: Теперь товар знает, что у него есть отзывы!
    // [JsonIgnore] нужен, чтобы сервер не ушел в бесконечный цикл при отправке JSON
    [JsonIgnore]
    public List<Review> Reviews { get; set; } = new();
}