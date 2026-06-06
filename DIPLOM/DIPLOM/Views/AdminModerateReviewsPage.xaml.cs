using Microsoft.Maui.Controls;
using DIPLOM.ViewModels;
using System;

namespace DIPLOM.Views;

public partial class AdminModerateReviewsPage : ContentPage
{
    private readonly AdminModerateReviewsViewModel _vm;

    public AdminModerateReviewsPage(AdminModerateReviewsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;

        Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping("NoUnderline", (h, v) =>
        {
#if ANDROID
            h.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#endif
        });
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadReviewsCommand.Execute(null);
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}