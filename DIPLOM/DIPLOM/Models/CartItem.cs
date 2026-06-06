using CommunityToolkit.Mvvm.ComponentModel;

namespace DIPLOM.Models;

public partial class CartItem : ObservableObject
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }

    [ObservableProperty]
    int count;

    // Ссылка на продукт
    [ObservableProperty]
    Product product;

    // ОСТАВЛЯЕМ ТОЛЬКО ОДНО ЭТО СВОЙСТВО, ЧТОБЫ НЕ БЫЛО ДУБЛИКАТОВ
    public bool IsFavorite => Product?.IsFavorite ?? false;

    // ПУБЛИЧНЫЙ МЕТОД: Позволяет ViewModel легально запустить анимацию цвета
    public void UpdateFavoriteUI()
    {
        OnPropertyChanged(nameof(IsFavorite));
    }
}