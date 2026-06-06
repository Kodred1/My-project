using Microsoft.Maui.Controls;
using DIPLOM.ViewModels;
using System;

namespace DIPLOM.Views;

public partial class AdminManagePvzPage : ContentPage
{
    private readonly AdminManagePvzViewModel _vm;

    public AdminManagePvzPage(AdminManagePvzViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadPvzsCommand.Execute(null);
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}