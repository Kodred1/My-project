using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using DIPLOM.Models;
using DIPLOM.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using Microsoft.Maui.ApplicationModel;
using System.Linq;
using System.Collections.Generic;
using System;

namespace DIPLOM.ViewModels;

public partial class CatalogViewModel : BaseViewModel
{
    private readonly DatabaseService _db;
    private List<Product> _allProducts = new();

    [ObservableProperty] ObservableCollection<Product> products = new();
    [ObservableProperty] ObservableCollection<string> categories = new();
    [ObservableProperty] string selectedCategory;
    [ObservableProperty] string searchText;

    public CatalogViewModel(DatabaseService db)
    {
        _db = db;

        WeakReferenceMessenger.Default.Register<FavoriteChangedMessage>(this, (r, m) =>
        {
            var product = _allProducts.FirstOrDefault(p => p.Id == m.Value);
            if (product != null) MainThread.BeginInvokeOnMainThread(() => product.IsFavorite = m.IsFavorite);
        });

        WeakReferenceMessenger.Default.Register<CartChangedMessage>(this, (r, m) =>
        {
            var product = _allProducts.FirstOrDefault(p => p.Id == m.Value);
            if (product != null)
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    product.IsInCart = m.IsInCart;
                    product.CartCount = m.Count;
                });
            }
        });
    }

    public async Task LoadDataAsync()
    {
        try
        {
            _allProducts = await _db.GetProducts();
            int userId = Preferences.Default.Get("UserId", 0);

            if (userId > 0)
            {
                var favorites = await _db.GetFavorites();
                var cartItems = await _db.GetCartItems();

                foreach (var p in _allProducts)
                {
                    p.IsFavorite = favorites.Any(f => f.ProductId == p.Id);
                    var cartItem = cartItems.FirstOrDefault(c => c.ProductId == p.Id);
                    if (cartItem != null) { p.IsInCart = true; p.CartCount = cartItem.Count; }
                    else { p.IsInCart = false; p.CartCount = 0; }
                }
            }

            if (!Categories.Any())
            {
                var cats = new List<string> { "Все" };
                cats.AddRange(_allProducts.Select(p => p.Category).Distinct());
                Categories = new ObservableCollection<string>(cats);
                SelectedCategory = "Все";
            }
            else
            {
                FilterProducts();
            }
        }
        catch { }
    }

    partial void OnSearchTextChanged(string value) => FilterProducts();
    partial void OnSelectedCategoryChanged(string value) => FilterProducts();

    private void FilterProducts()
    {
        if (_allProducts == null || !_allProducts.Any()) return;

        var filtered = _allProducts.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SelectedCategory) && SelectedCategory != "Все")
            filtered = filtered.Where(p => p.Category == SelectedCategory);

        if (!string.IsNullOrWhiteSpace(SearchText))
            filtered = filtered.Where(p => p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase));

        Products = new ObservableCollection<Product>(filtered);
    }

    [RelayCommand]
    public async Task AddToFavorite(Product p)
    {
        if (p == null) return;
        int userId = Preferences.Default.Get("UserId", 0);
        if (userId == 0)
        {
            await Microsoft.Maui.Controls.Shell.Current.DisplayAlert("❤ Сохранение", "Пожалуйста, войдите в свой аккаунт.", "Понятно");
            return;
        }

        p.IsFavorite = !p.IsFavorite;

        try
        {
            var favorites = await _db.GetFavorites();
            var existingFav = favorites.FirstOrDefault(f => f.ProductId == p.Id);

            if (p.IsFavorite && existingFav == null)
            {
                await _db.AddFavorite(new Favorite { UserId = userId, ProductId = p.Id });
                WeakReferenceMessenger.Default.Send(new FavoriteChangedMessage(p.Id, true));
            }
            else if (!p.IsFavorite && existingFav != null)
            {
                await _db.RemoveFavorite(existingFav);
                WeakReferenceMessenger.Default.Send(new FavoriteChangedMessage(p.Id, false));
            }
        }
        catch { p.IsFavorite = !p.IsFavorite; }
    }

    // 📢 ПОЛНАЯ РАБОЧАЯ ЛОГИКА ДОБАВЛЕНИЯ В КОРЗИНУ
    [RelayCommand]
    public async Task AddToCart(Product p)
    {
        if (p == null) return;
        int userId = Preferences.Default.Get("UserId", 0);
        if (userId == 0)
        {
            await Microsoft.Maui.Controls.Shell.Current.DisplayAlert("🛍 Корзина", "Пожалуйста, войдите в свой аккаунт.", "Понятно");
            return;
        }

        try
        {
            var cartItem = new CartItem { ProductId = p.Id, UserId = userId, Count = 1 };
            await _db.AddToCart(cartItem);

            MainThread.BeginInvokeOnMainThread(() =>
            {
                p.IsInCart = true;
                p.CartCount = 1;
                WeakReferenceMessenger.Default.Send(new CartChangedMessage(p.Id, true, 1));
            });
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
                WeakReferenceMessenger.Default.Send(new CartChangedMessage(p.Id, true, p.CartCount));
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
                    WeakReferenceMessenger.Default.Send(new CartChangedMessage(p.Id, true, p.CartCount));
                }
            }
            else
            {
                p.IsInCart = false;
                p.CartCount = 0;
                if (item != null)
                {
                    await _db.RemoveCartItem(item);
                    WeakReferenceMessenger.Default.Send(new CartChangedMessage(p.Id, false, 0));
                }
            }
        }
        catch { }
    }

    [RelayCommand]
    async Task GoToDetails(Product p)
    {
        if (p == null) return;
        var navParams = new Dictionary<string, object> { { "Product", p } };
        await Microsoft.Maui.Controls.Shell.Current.GoToAsync("ProductDetailPage", navParams);
    }
}