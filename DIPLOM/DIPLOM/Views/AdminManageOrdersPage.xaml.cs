using Microsoft.Maui.Controls;
using DIPLOM.ViewModels;
using System;

namespace DIPLOM.Views;

public partial class AdminManageOrdersPage : ContentPage
{
    private readonly AdminManageOrdersViewModel _vm;

    public AdminManageOrdersPage(AdminManageOrdersViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    // При появлении экрана всегда обновляем список
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadOrdersCommand.Execute(null);
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}