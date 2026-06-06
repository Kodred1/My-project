using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using DIPLOM.Models;
using DIPLOM.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace DIPLOM.ViewModels;

[QueryProperty(nameof(Product), "Product")]
public partial class ProductDetailViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] Product product;
    [ObservableProperty] bool isFavorite;
    [ObservableProperty] bool isInCart;
    [ObservableProperty] int cartCount;

    // Свойства для плашки отзывов
    [ObservableProperty] double averageRating = 0;
    [ObservableProperty] int reviewsCount = 0;

    [ObservableProperty] ObservableCollection<Product> similarProducts = new();

    public ProductDetailViewModel(DatabaseService db)
    {
        _db = db;

        // Слушаем сигналы из других окон
        WeakReferenceMessenger.Default.Register<FavoriteChangedMessage>(this, (r, m) =>
        {
            if (Product != null && Product.Id == m.Value)
                MainThread.BeginInvokeOnMainThread(() => IsFavorite = m.IsFavorite);
        });

        WeakReferenceMessenger.Default.Register<CartChangedMessage>(this, (r, m) =>
        {
            if (Product != null && Product.Id == m.Value)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    IsInCart = m.IsInCart;
                    CartCount = m.Count;
                });
            }
        });
    }

    public async Task LoadStatus()
    {
        if (Product == null) return;

        // 1. Грузим лайки и корзину
        int userId = Preferences.Default.Get("UserId", 0);
        if (userId > 0)
        {
            var fav = await _db.IsFavorite(Product.Id);
            var cartItems = await _db.GetCartItems();
            var currentCartItem = cartItems.FirstOrDefault(c => c.ProductId == Product.Id);

            // ЗАЩИТА: Обновляем интерфейс строго в главном потоке
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsFavorite = fav;
                if (currentCartItem != null)
                {
                    IsInCart = true;
                    CartCount = currentCartItem.Count;
                }
                else
                {
                    IsInCart = false;
                    CartCount = 0;
                }
            });
        }

        // 2. Грузим статистику отзывов для плашки
        var reviews = await _db.GetProductReviews(Product.Id);
        if (reviews.Count > 0)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                ReviewsCount = reviews.Count;
                AverageRating = System.Math.Round(reviews.Average(r => r.Rating), 1);
            });
        }

        // 3. Грузим похожие товары
        var allProducts = await _db.GetProducts();
        var similar = allProducts.Where(p => p.CategoryId == Product.CategoryId && p.Id != Product.Id).Take(5);

        MainThread.BeginInvokeOnMainThread(() =>
        {
            SimilarProducts = new ObservableCollection<Product>(similar);
        });
    }

    [RelayCommand]
    async Task GoToReviews()
    {
        if (Product == null) return;
        var parameters = new Dictionary<string, object> { { "Product", Product } };
        await Shell.Current.GoToAsync("ProductReviewsPage", parameters);
    }

    [RelayCommand]
    async Task GoToSimilar(Product p)
    {
        if (p == null) return;
        var parameters = new Dictionary<string, object> { { "Product", p } };
        await Shell.Current.GoToAsync("ProductDetailPage", parameters);
    }

    [RelayCommand]
    async Task AddToCart()
    {
        int userId = Preferences.Default.Get("UserId", 0);
        if (userId == 0) return;
        try
        {
            var cartItem = new CartItem { ProductId = Product.Id, UserId = userId, Count = 1 };
            await _db.AddToCart(cartItem);
            MainThread.BeginInvokeOnMainThread(() =>
            {
                IsInCart = true;
                CartCount = 1;
                WeakReferenceMessenger.Default.Send(new CartChangedMessage(Product.Id, true, 1));
            });
        }
        catch { }
    }

    [RelayCommand]
    async Task IncreaseCart()
    {
        CartCount++;
        var cartItems = await _db.GetCartItems();
        var item = cartItems.FirstOrDefault(c => c.ProductId == Product.Id);
        if (item != null)
        {
            item.Count = CartCount;
            await _db.UpdateCartItem(item);
            WeakReferenceMessenger.Default.Send(new CartChangedMessage(Product.Id, true, CartCount));
        }
    }

    [RelayCommand]
    async Task DecreaseCart()
    {
        var cartItems = await _db.GetCartItems();
        var item = cartItems.FirstOrDefault(c => c.ProductId == Product.Id);
        if (CartCount > 1)
        {
            CartCount--;
            if (item != null)
            {
                item.Count = CartCount;
                await _db.UpdateCartItem(item);
                WeakReferenceMessenger.Default.Send(new CartChangedMessage(Product.Id, true, CartCount));
            }
        }
        else
        {
            // Здесь MainThread не нужен, так как XAML сам дергает эту команду из UI
            IsInCart = false;
            CartCount = 0;
            if (item != null)
            {
                await _db.RemoveCartItem(item);
                WeakReferenceMessenger.Default.Send(new CartChangedMessage(Product.Id, false, 0));
            }
        }
    }

    [RelayCommand]
    async Task GoToQuestions()
    {
        if (Product == null) return;
        var parameters = new Dictionary<string, object> { { "Product", Product } };
        await Shell.Current.GoToAsync("ProductQuestionsPage", parameters);
    }

    [RelayCommand]
    async Task ToggleFavorite()
    {
        int userId = Preferences.Default.Get("UserId", 0);
        if (userId == 0) return;

        var favorites = await _db.GetFavorites();
        var existingFav = favorites.FirstOrDefault(f => f.ProductId == Product.Id);

        if (!IsFavorite)
        {
            if (existingFav == null) await _db.AddFavorite(new Favorite { ProductId = Product.Id, UserId = userId });
            MainThread.BeginInvokeOnMainThread(() => { IsFavorite = true; WeakReferenceMessenger.Default.Send(new FavoriteChangedMessage(Product.Id, true)); });
        }
        else
        {
            if (existingFav != null) await _db.RemoveFavorite(existingFav);
            MainThread.BeginInvokeOnMainThread(() => { IsFavorite = false; WeakReferenceMessenger.Default.Send(new FavoriteChangedMessage(Product.Id, false)); });
        }
    }

    // ИСПРАВЛЕННЫЙ МЕТОД: Принудительно заставляем интерфейс перерисоваться
    public async Task RefreshCartStatusAsync()
    {
        if (Product == null) return;

        var cartItems = await _db.GetCartItems();
        var itemInCart = cartItems.FirstOrDefault(c => c.ProductId == Product.Id);

        // ЖЕСТКИЙ ПРИКАЗ: Изменять UI только в главном потоке!
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (itemInCart != null)
            {
                CartCount = itemInCart.Count;
                IsInCart = true;
            }
            else
            {
                CartCount = 0;
                IsInCart = false;
            }
        });
    }
}