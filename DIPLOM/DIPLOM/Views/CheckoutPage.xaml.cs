using DIPLOM.ViewModels;
using Microsoft.Maui.Controls;

namespace DIPLOM.Views;

public partial class CheckoutPage : ContentPage
{
    private readonly CheckoutViewModel _vm;

    public CheckoutPage(CheckoutViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadCheckoutDataAsync();
    }
}