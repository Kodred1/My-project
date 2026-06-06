using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace DIPLOM.ViewModels;

public partial class CheckoutViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] decimal itemsTotalPrice;
    [ObservableProperty] int itemsCount;
    [ObservableProperty] decimal deliveryPrice = 350;
    [ObservableProperty] decimal discount = 0;

    [ObservableProperty] string selectedPayment = "Card";
    [ObservableProperty] bool payAfterReceipt;

    [ObservableProperty] bool isDeliverySheetVisible;
    public string[] DeliveryPoints { get; } = new[]
    {
        "ул. Ленина, д. 45 (Магазин 'Рыболов')",
        "пр. Мира, д. 12 (ПВЗ СДЭК)",
        "ул. Пушкина, д. 8 (Постамат Яндекс)"
    };
    [ObservableProperty] string selectedPoint = "Выберите пункт выдачи";
    [ObservableProperty] bool isSuccessVisible;

    public decimal FinalPrice => ItemsTotalPrice + DeliveryPrice - Discount;
    public decimal PriceNow => PayAfterReceipt ? 0 : FinalPrice;
    public string PriceLaterText => PayAfterReceipt ? $"При получении: {FinalPrice:N0} ₽" : "";
    public string BottomInfo => $"{ItemsCount} товаров • ~1.2 кг";

    public CheckoutViewModel(DatabaseService db) => _db = db;

    public async Task LoadCheckoutDataAsync()
    {
        var items = await _db.GetCartItems();
        var products = await _db.GetProducts();

        decimal sum = 0; int count = 0;
        foreach (var item in items)
        {
            var p = products.FirstOrDefault(x => x.Id == item.ProductId);
            if (p != null) { sum += p.Price * item.Count; count += item.Count; }
        }
        ItemsTotalPrice = sum; ItemsCount = count; RefreshPrices();
    }

    partial void OnPayAfterReceiptChanged(bool value) => RefreshPrices();
    void RefreshPrices()
    {
        OnPropertyChanged(nameof(FinalPrice)); OnPropertyChanged(nameof(PriceNow));
        OnPropertyChanged(nameof(PriceLaterText)); OnPropertyChanged(nameof(BottomInfo));
    }

    [RelayCommand] void OpenDeliverySheet() => IsDeliverySheetVisible = true;
    [RelayCommand] void CloseDeliverySheet() => IsDeliverySheetVisible = false;
    [RelayCommand] void PickPoint(string point) { SelectedPoint = point; IsDeliverySheetVisible = false; }
    [RelayCommand] void SelectPayment(string method) => SelectedPayment = method;

    [RelayCommand]
    async Task Pay()
    {
        if (SelectedPoint == "Выберите пункт выдачи") return;

        int userId = Preferences.Default.Get("UserId", 0);
        var cartItems = await _db.GetCartItems();
        var products = await _db.GetProducts();

        // 1. ФОРМИРУЕМ ЗАКАЗ В БД
        var newOrder = new Order
        {
            UserId = userId,
            TotalAmount = FinalPrice,
            StatusId = 2, // Оформлен
            DeliveryAddress = SelectedPoint,
            CreatedAt = System.DateTime.UtcNow,
            OrderItems = cartItems.Select(c => new OrderItem
            {
                ProductId = c.ProductId,
                Quantity = c.Count,
                UnitPrice = products.FirstOrDefault(p => p.Id == c.ProductId)?.Price ?? 0
            }).ToList()
        };

        // 2. ОТПРАВЛЯЕМ И ЧИСТИМ КОРЗИНУ
        await _db.CreateOrder(newOrder);
        await _db.ClearCart();

        IsSuccessVisible = true;
        await Task.Delay(2500); // Эффект ВАУ
        IsSuccessVisible = false;
        await Shell.Current.Navigation.PopToRootAsync();
    }
}