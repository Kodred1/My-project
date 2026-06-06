using Microsoft.Maui.Controls;
using DIPLOM.ViewModels;
using System;

namespace DIPLOM.Views;

public partial class PurchasesPage : ContentPage
{
    private readonly PurchasesViewModel _vm;

    public PurchasesPage(PurchasesViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    // 📢 ЖЕЛЕЗОБЕТОННО ЗАГРУЖАЕМ ДАННЫЕ ПРИ ОТКРЫТИИ
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_vm != null)
        {
            // Если у тебя метод получения заказов называется иначе (например GetOrdersAsync), замени тут.
            // Но обычно он у тебя называется LoadDataAsync
            await _vm.LoadOrdersAsync();
        }
    }

    // 📢 РАБОЧАЯ КНОПКА НАЗАД
    private async void GoBack_Tapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}