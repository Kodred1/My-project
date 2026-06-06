using CommunityToolkit.Mvvm.ComponentModel;

namespace DIPLOM.Models;

// 📢 ТЕПЕРЬ ЭТО OBSERVABLE OBJECT! ЛАЙКИ БУДУТ РАБОТАТЬ МОМЕНТАЛЬНО!
public partial class Product : ObservableObject
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Image { get; set; }
    public int Quantity { get; set; }
    public bool IsActive { get; set; }

    public string Category { get; set; }
    public int CategoryId { get; set; }

    // 📢 НОВЫЕ ПОЛЯ ОТ СЕРВЕРА
    public double Rating { get; set; }
    public int ReviewsCount { get; set; }

    // Свойства для визуала 
    [ObservableProperty] bool isFavorite;
    [ObservableProperty] bool isInCart;
    [ObservableProperty] int cartCount;
}