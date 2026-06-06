using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace DIPLOM.ViewModels;

public partial class AdminManageOrdersViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty]
    ObservableCollection<Order> ordersList = new();

    [ObservableProperty]
    bool isRefreshing;

    // 📢 ПАРАМЕТРЫ ДЛЯ КАСТОМНОГО ВЫБОРА СТАТУСА
    [ObservableProperty] bool isStatusPickerVisible;
    [ObservableProperty] Order selectedOrderForChange; // Запоминаем, для какого заказа меняем

    public List<OrderStatusModel> Statuses { get; } = new()
    {
        new() { Id = 1, Name = "Новый", Color = "#FF6600" },
        new() { Id = 2, Name = "Оформлен", Color = "#FF6600" },
        new() { Id = 3, Name = "Передан в доставку", Color = "#32D74B" },
        new() { Id = 4, Name = "В сортировочном центре", Color = "#00D4C8" },
        new() { Id = 5, Name = "В пункте выдачи", Color = "#00D4C8" },
        new() { Id = 6, Name = "Получен", Color = "#00D4C8" }
    };

    public AdminManageOrdersViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task LoadOrders()
    {
        IsRefreshing = true;
        try
        {
            var orders = await _db.GetAllOrders();
            OrdersList = new ObservableCollection<Order>(orders);
        }
        catch { }
        finally
        {
            IsRefreshing = false;
        }
    }

    // 📢 ОТКРЫТЬ КАСТОМНУЮ ШТОРКУ
    [RelayCommand]
    public void OpenStatusPicker(Order order)
    {
        if (order == null) return;
        SelectedOrderForChange = order;
        IsStatusPickerVisible = true; // Плавно показываем шторку
    }

    // 📢 ЗАКРЫТЬ ШТОРКУ (По крестику или фону)
    [RelayCommand]
    public void CloseStatusPicker()
    {
        IsStatusPickerVisible = false;
        SelectedOrderForChange = null;
    }

    // 📢 ВЫБРАТЬ НОВЫЙ СТАТУС В ШТОРКЕ
    [RelayCommand]
    public async Task ConfirmStatusChange(OrderStatusModel newStatus)
    {
        if (SelectedOrderForChange == null || newStatus == null) return;

        // Плавно скрываем
        IsStatusPickerVisible = false;

        // Если статус тот же, ничего не делаем
        if (SelectedOrderForChange.StatusId == newStatus.Id)
        {
            SelectedOrderForChange = null;
            return;
        }

        try
        {
            await _db.UpdateOrderStatus(SelectedOrderForChange.Id, newStatus.Id);
            await LoadOrders(); // Перезагружаем список для обновления цветов
        }
        catch { }
        finally
        {
            SelectedOrderForChange = null;
        }
    }
}

// 📢 Маленькая вспомогательная модель для списка статусов в шторке
public class OrderStatusModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Color { get; set; }
}