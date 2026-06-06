using System;
using System.Collections.Generic;
using System.Linq;

namespace DIPLOM.Models;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string DeliveryAddress { get; set; }

    public int? PvzId { get; set; } // ID выбранного пункта выдачи
    public Pvz Pvz { get; set; }    // Навигационное свойство для загрузки данных ПВЗ

    // Строгая привязка к статусам
    public int StatusId { get; set; }
    public OrderStatus Status { get; set; }

    public List<OrderItem> OrderItems { get; set; } = new();

    // ==========================================
    // СВОЙСТВА ДЛЯ КРАСИВОГО ИНТЕРФЕЙСА (Не идут в БД)
    // ==========================================
    public string DisplayOrderNumber => $"№ {CreatedAt:yyyyMM}-{Id:D4}";
    public string DeliveryDateText => $"Доставим {CreatedAt.AddDays(3):dd MMMM с 10:00 до 18:00}";
    public int ItemsCount => OrderItems?.Sum(i => i.Quantity) ?? 0;
    public string FirstImageUrl { get; set; }

    // Динамические цвета плашки статуса
    public string StatusColor => Status?.Name switch
    {
        "Новый" or "Оформлен" => "#FF6600",
        "Передан в доставку" => "#32D74B",
        "В сортировочном центре" or "В пункте выдачи" or "Получен" => "#00D4C8",
        _ => "#8BA8B3"
    };

    // Таймлайн (Шторка). Цвета переключаются сами!
    public string Step1Color => "#32D74B";
    public string Step2Color => (Status?.Name == "Передан в доставку" || Status?.Name == "В сортировочном центре" || Status?.Name == "В пункте выдачи" || Status?.Name == "Получен") ? "#32D74B" : "#102A32";
    public string Step3Color => (Status?.Name == "В сортировочном центре" || Status?.Name == "В пункте выдачи" || Status?.Name == "Получен") ? "#32D74B" : "#102A32";
    public string Step4Color => (Status?.Name == "В пункте выдачи" || Status?.Name == "Получен") ? "#32D74B" : "#102A32";

    // Вытаскиваем имя самого первого товара в заказе
    public string FirstProductName => OrderItems?.FirstOrDefault()?.Product?.Name ?? "Снасти";

    // Цвет для нового 5-го шага
    public Microsoft.Maui.Graphics.Color Step5Color => StatusId >= 5 ? Microsoft.Maui.Graphics.Color.FromArgb("#73A5A5") : Microsoft.Maui.Graphics.Color.FromArgb("#2D313A");
}