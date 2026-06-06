using DIPLOM.ViewModels;
using Microsoft.Maui.Controls;

namespace DIPLOM.Views;

public partial class CartPage : ContentPage
{
    private readonly CartViewModel _vm;

    public CartPage(CartViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    // ЭТОТ МЕТОД ЗАПУСКАЕТСЯ КАЖДЫЙ РАЗ, КОГДА ОТКРЫВАЕТСЯ КОРЗИНА
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadCartAsync();
    }
}