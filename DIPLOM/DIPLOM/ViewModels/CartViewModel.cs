using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using DIPLOM.Models;
using DIPLOM.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;

namespace DIPLOM.ViewModels;

public partial class CartViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] ObservableCollection<CartItem> cartItems = new();
    [ObservableProperty] decimal totalPrice;
    [ObservableProperty] bool hasItems;

    public CartViewModel(DatabaseService db) => _db = db;

    public async Task LoadCartAsync()
    {
        var items = await _db.GetCartItems();
        var products = await _db.GetProducts();
        var favorites = await _db.GetFavorites();

        var newList = new ObservableCollection<CartItem>();
        decimal sum = 0;

        foreach (var item in items)
        {
            item.Product = products.FirstOrDefault(p => p.Id == item.ProductId);

            if (item.Product != null)
            {
                item.Product.IsFavorite = favorites.Any(f => f.ProductId == item.Product.Id);
                sum += item.Product.Price * item.Count;
                newList.Add(item);
            }
        }

        CartItems = newList;
        TotalPrice = sum;
        HasItems = CartItems.Count > 0;
    }

    [RelayCommand]
    async Task ToggleFavorite(CartItem item)
    {
        if (item?.Product == null) return;
        int userId = Microsoft.Maui.Storage.Preferences.Default.Get("UserId", 0);
        if (userId == 0) return;

        if (item.Product.IsFavorite)
        {
            var fav = (await _db.GetFavorites()).FirstOrDefault(f => f.ProductId == item.Product.Id);
            if (fav != null) await _db.RemoveFavorite(fav);
            item.Product.IsFavorite = false;
            WeakReferenceMessenger.Default.Send(new FavoriteChangedMessage(item.Product.Id, false));
        }
        else
        {
            await _db.AddFavorite(new Favorite { ProductId = item.Product.Id, UserId = userId });
            item.Product.IsFavorite = true;
            WeakReferenceMessenger.Default.Send(new FavoriteChangedMessage(item.Product.Id, true));
        }
        item.UpdateFavoriteUI();
    }

    [RelayCommand]
    async Task RemoveItem(CartItem item)
    {
        if (item == null) return;
        await _db.RemoveCartItem(item);
        WeakReferenceMessenger.Default.Send(new CartChangedMessage(item.ProductId, false, 0));
        await LoadCartAsync();
    }

    [RelayCommand]
    async Task IncreaseQty(CartItem item)
    {
        if (item == null) return;
        item.Count++;
        await _db.UpdateCartItem(item);
        TotalPrice = CartItems.Where(x => x.Product != null).Sum(x => x.Product.Price * x.Count);
        WeakReferenceMessenger.Default.Send(new CartChangedMessage(item.ProductId, true, item.Count));
    }

    [RelayCommand]
    async Task DecreaseQty(CartItem item)
    {
        if (item == null) return;
        if (item.Count > 1)
        {
            item.Count--;
            await _db.UpdateCartItem(item);
            TotalPrice = CartItems.Where(x => x.Product != null).Sum(x => x.Product.Price * x.Count);
            WeakReferenceMessenger.Default.Send(new CartChangedMessage(item.ProductId, true, item.Count));
        }
        else
        {
            await _db.RemoveCartItem(item);
            WeakReferenceMessenger.Default.Send(new CartChangedMessage(item.ProductId, false, 0));
            await LoadCartAsync();
        }
    }

    [RelayCommand]
    async Task GoToCheckout()
    {
        if (CartItems.Count == 0) return;
        await Microsoft.Maui.Controls.Shell.Current.GoToAsync("CheckoutPage");
    }
}