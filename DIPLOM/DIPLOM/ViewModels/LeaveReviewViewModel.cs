using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System;
using System.Threading.Tasks;

namespace DIPLOM.ViewModels;

[QueryProperty(nameof(ProductToReview), "ProductToReview")]
public partial class LeaveReviewViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] Product productToReview;

    [ObservableProperty] double rating = 5.0;
    [ObservableProperty] string reviewText;

    public LeaveReviewViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    async Task SubmitReview()
    {
        if (string.IsNullOrWhiteSpace(ReviewText))
        {
            await Shell.Current.DisplayAlert("Внимание", "Пожалуйста, напишите ваш отзыв о товаре.", "ОК");
            return;
        }

        int userId = Preferences.Default.Get("UserId", 0);
        string userName = Preferences.Default.Get("UserName", "Покупатель");

        var review = new Review
        {
            ProductId = ProductToReview.Id,
            UserId = userId,
            UserName = userName,

            // ИСПРАВЛЕНА ОШИБКА: Убрали (decimal), теперь double = double
            Rating = Math.Round(Rating, 1),

            Text = ReviewText
        };

        await _db.AddReview(review);

        await Shell.Current.DisplayAlert("Готово!", "Отзыв успешно отправлен на сервер.", "Отлично");
        await Shell.Current.GoToAsync("..");
    }
}