using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using System.Linq;

namespace DIPLOM.ViewModels;

public partial class FavoritesViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    // 📢 ИСПРАВЛЕНО: Теперь называется ровно так, как ждет твой интерфейс
    [ObservableProperty]
    ObservableCollection<Product> favoritesList = new();

    public FavoritesViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task LoadDataAsync()
    {
        int userId = Preferences.Default.Get("UserId", 0);
        if (userId == 0)
        {
            FavoritesList.Clear();
            return;
        }

        try
        {
            // Получаем лайки и товары
            var allFavs = await _db.GetFavorites();
            var myFavIds = allFavs.Where(f => f.UserId == userId).Select(f => f.ProductId).ToList();

            var allProducts = await _db.GetProducts();
            var myFavProducts = allProducts.Where(p => myFavIds.Contains(p.Id)).ToList();

            // Проверяем статус корзины, чтобы свайп работал корректно
            var cartItems = await _db.GetCartItems();
            var myCartItems = cartItems.Where(c => c.UserId == userId).ToList();

            foreach (var p in myFavProducts)
            {
                p.IsFavorite = true;
                var cartItem = myCartItems.FirstOrDefault(c => c.ProductId == p.Id);
                if (cartItem != null)
                {
                    p.IsInCart = true;
                    p.CartCount = cartItem.Count;
                }
                else
                {
                    p.IsInCart = false;
                    p.CartCount = 0;
                }
            }

            FavoritesList = new ObservableCollection<Product>(myFavProducts);
        }
        catch { }
    }

    [RelayCommand]
    public async Task RemoveFavorite(Product p)
    {
        if (p == null) return;
        int userId = Preferences.Default.Get("UserId", 0);
        try
        {
            var allFavs = await _db.GetFavorites();
            var favItem = allFavs.FirstOrDefault(f => f.ProductId == p.Id && f.UserId == userId);

            if (favItem != null)
            {
                await _db.RemoveFavorite(favItem);
                FavoritesList.Remove(p); // Сразу убираем с экрана
            }
        }
        catch { }
    }

    // 📢 МЕТОДЫ ДЛЯ СВАЙПА КОРЗИНЫ
    [RelayCommand]
    public async Task AddToCart(Product p)
    {
        if (p == null) return;
        int userId = Preferences.Default.Get("UserId", 0);
        if (userId == 0) return;

        try
        {
            await _db.AddToCart(new CartItem { ProductId = p.Id, UserId = userId, Count = 1 });
            p.IsInCart = true;
            p.CartCount = 1;
        }
        catch { }
    }

    [RelayCommand]
    public async Task IncreaseCart(Product p)
    {
        if (p == null) return;
        p.CartCount++;
        try
        {
            var cartItems = await _db.GetCartItems();
            var item = cartItems.FirstOrDefault(c => c.ProductId == p.Id);
            if (item != null)
            {
                item.Count = p.CartCount;
                await _db.UpdateCartItem(item);
            }
        }
        catch { }
    }

    [RelayCommand]
    public async Task DecreaseCart(Product p)
    {
        if (p == null) return;
        try
        {
            var cartItems = await _db.GetCartItems();
            var item = cartItems.FirstOrDefault(c => c.ProductId == p.Id);

            if (p.CartCount > 1)
            {
                p.CartCount--;
                if (item != null)
                {
                    item.Count = p.CartCount;
                    await _db.UpdateCartItem(item);
                }
            }
            else
            {
                p.IsInCart = false;
                p.CartCount = 0;
                if (item != null) await _db.RemoveCartItem(item);
            }
        }
        catch { }
    }
}