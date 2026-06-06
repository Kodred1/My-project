using Microsoft.Maui.Controls;
using DIPLOM.ViewModels;

namespace DIPLOM.Views;

public partial class FavoritesPage : ContentPage
{
    private readonly FavoritesViewModel _vm;

    public FavoritesPage(FavoritesViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    // 📢 ЗАГРУЖАЕМ ДАННЫЕ КАЖДЫЙ РАЗ ПРИ ПОЯВЛЕНИИ ЭКРАНА
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_vm != null)
        {
            await _vm.LoadDataAsync();
        }
    }
}