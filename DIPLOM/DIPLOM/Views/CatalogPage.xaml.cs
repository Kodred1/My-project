using Microsoft.Maui.Controls;
using DIPLOM.ViewModels;

namespace DIPLOM.Views;

public partial class CatalogPage : ContentPage
{
    public CatalogPage(CatalogViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

        // Жестко отключаем дефолтную линию под полем Entry на Android
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoUnderline", (h, v) =>
        {
#if ANDROID
            h.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#endif
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is CatalogViewModel vm)
        {
            await vm.LoadDataAsync();
        }
    }
}