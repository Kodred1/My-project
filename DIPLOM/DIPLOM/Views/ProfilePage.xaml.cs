using DIPLOM.ViewModels;
using Microsoft.Maui.Controls;

namespace DIPLOM.Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage(ProfileViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    // ВОТ ЭТА МАГИЯ ЗАСТАВИТ ПРОФИЛЬ ОБНОВЛЯТЬСЯ
    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Дергаем метод Refresh() из твоей ViewModel при каждом открытии вкладки
        if (BindingContext is ProfileViewModel vm)
        {
            vm.Refresh();
        }
    }
}