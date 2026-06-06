using Microsoft.Maui.Controls;
using DIPLOM.ViewModels;
using System;

namespace DIPLOM.Views;

public partial class AdminAddProductPage : ContentPage
{
    public AdminAddProductPage(AdminAddProductViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

        // СТРАХОВКА: Убиваем синюю линию на Android, если вдруг MAUI решит ее нарисовать
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoUnderline", (h, v) =>
        {
#if ANDROID
            h.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#endif
        });

        Microsoft.Maui.Handlers.EditorHandler.Mapper.AppendToMapping("NoUnderline", (h, v) =>
        {
#if ANDROID
            h.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#endif
        });
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}