using CommunityToolkit.Mvvm.ComponentModel;

namespace DIPLOM.Models;

public partial class Favorite : ObservableObject
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public string Image { get; set; }

    [ObservableProperty] bool isInCart;

    // ДОБАВИЛИ: Теперь Избранное знает, сколько штук в корзине!
    [ObservableProperty] int cartCount;
}