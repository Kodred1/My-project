using Microsoft.Maui.Controls;
using DIPLOM.ViewModels;

namespace DIPLOM.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;

        // 📢 УБИВАЕМ СИНЮЮ ЛИНИЮ У ВСЕХ ПОЛЕЙ ВВОДА НА ANDROID
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoUnderline", (h, v) =>
        {
#if ANDROID
            h.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#endif
        });
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        // Сбрасываем поля при каждом открытии окна
        if (BindingContext is LoginViewModel vm)
        {
            vm.Init();
        }
    }
}