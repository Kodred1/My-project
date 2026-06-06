using System;
using System.Text.Json.Serialization;

namespace Diplom.API.Models;

public class Review
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    [JsonIgnore]
    public Product? Product { get; set; }

    public int UserId { get; set; }
    [JsonIgnore]
    public User? User { get; set; }
    public string? AdminAnswer { get; set; }
    public string UserName { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.UtcNow;
}