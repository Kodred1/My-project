using Microsoft.Maui.Controls;
using DIPLOM.ViewModels;
using System;

namespace DIPLOM.Views;

public partial class AdminAnswerQuestionsPage : ContentPage
{
    private readonly AdminAnswerQuestionsViewModel _vm;

    public AdminAnswerQuestionsPage(AdminAnswerQuestionsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;

        // Отключаем синюю линию на Android для Editor'а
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
        _vm.LoadQuestionsCommand.Execute(null);
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}