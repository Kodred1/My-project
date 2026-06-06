using System;
using System.Collections.Generic;

namespace Diplom.API.Models;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int StatusId { get; set; }
    public OrderStatus? Status { get; set; }

    public string? DeliveryAddress { get; set; }

    public List<OrderItem> OrderItems { get; set; } = new();

    public int? PvzId { get; set; } // ID выбранного пункта выдачи
    public Pvz Pvz { get; set; }    // Навигационное свойство для загрузки данных ПВЗ
}