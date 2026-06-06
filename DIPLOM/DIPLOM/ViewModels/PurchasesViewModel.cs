using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;

namespace DIPLOM.ViewModels;

public partial class PurchasesViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] ObservableCollection<Order> orders = new();
    [ObservableProperty] bool isRouteSheetVisible;
    [ObservableProperty] Order selectedOrder;

    public PurchasesViewModel(DatabaseService db) => _db = db;

    public async Task LoadOrdersAsync()
    {
        var userOrders = await _db.GetUserOrders();
        var products = await _db.GetProducts();

        foreach (var order in userOrders)
        {
            if (order.OrderItems != null && order.OrderItems.Any())
            {
                var firstItem = order.OrderItems.First();
                var prod = products.FirstOrDefault(p => p.Id == firstItem.ProductId);
                order.FirstImageUrl = prod?.Image ?? "dotnet_bot.png";
            }
        }

        Orders = new ObservableCollection<Order>(userOrders);
    }

    [RelayCommand] void OpenRoute(Order order) { SelectedOrder = order; IsRouteSheetVisible = true; }
    [RelayCommand] void CloseRoute() => IsRouteSheetVisible = false;
}