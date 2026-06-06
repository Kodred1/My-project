using Microsoft.Maui.Controls;
using DIPLOM.ViewModels;
using System;

namespace DIPLOM.Views;

public partial class ProductDetailPage : ContentPage
{
    private readonly ProductDetailViewModel _vm;

    public ProductDetailPage(ProductDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.RefreshCartStatusAsync();
        await _vm.LoadStatus();
    }

    // 📢 ЖЕЛЕЗОБЕТОННАЯ КНОПКА НАЗАД
    private async void GoBack_Tapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}