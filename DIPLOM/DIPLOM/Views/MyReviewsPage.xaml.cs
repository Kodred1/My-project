using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System;

namespace DIPLOM.Views;

public partial class MyReviewsPage : ContentPage
{
    public MyReviewsPage()
    {
        InitializeComponent();
    }

    // Железобетонная кнопка назад
    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    // 📢 КЛИК ПО ВКЛАДКЕ "ЖДУТ ОТЗЫВА"
    private void OnPendingTabTapped(object sender, EventArgs e)
    {
        // Красим активную вкладку
        if (Application.Current.Resources.TryGetValue("PrimaryAccent", out var primaryAccent))
            PendingTabBorder.BackgroundColor = (Color)primaryAccent;

        PendingTabLabel.TextColor = Color.FromArgb("#1C1E24");

        // Обесцвечиваем соседнюю вкладку
        CompletedTabBorder.BackgroundColor = Colors.Transparent;
        if (Application.Current.Resources.TryGetValue("MutedText", out var mutedText))
            CompletedTabLabel.TextColor = (Color)mutedText;

        // Переключаем контент
        PendingContent.IsVisible = true;
        CompletedContent.IsVisible = false;
    }

    // 📢 КЛИК ПО ВКЛАДКЕ "МОИ ОТЗЫВЫ"
    private void OnCompletedTabTapped(object sender, EventArgs e)
    {
        // Красим активную вкладку
        if (Application.Current.Resources.TryGetValue("PrimaryAccent", out var primaryAccent))
            CompletedTabBorder.BackgroundColor = (Color)primaryAccent;

        CompletedTabLabel.TextColor = Color.FromArgb("#1C1E24");

        // Обесцвечиваем соседнюю вкладку
        PendingTabBorder.BackgroundColor = Colors.Transparent;
        if (Application.Current.Resources.TryGetValue("MutedText", out var mutedText))
            PendingTabLabel.TextColor = (Color)mutedText;

        // Переключаем контент
        PendingContent.IsVisible = false;
        CompletedContent.IsVisible = true;
    }
}