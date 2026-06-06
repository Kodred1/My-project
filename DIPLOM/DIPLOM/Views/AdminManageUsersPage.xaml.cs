using Microsoft.Maui.Controls;
using DIPLOM.ViewModels;
using System;

namespace DIPLOM.Views;

public partial class AdminManageUsersPage : ContentPage
{
    private readonly AdminManageUsersViewModel _vm;

    public AdminManageUsersPage(AdminManageUsersViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadUsersCommand.Execute(null);
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}