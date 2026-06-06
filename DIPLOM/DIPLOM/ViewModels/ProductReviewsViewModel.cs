using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using System.Collections.ObjectModel;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Threading.Tasks;

namespace DIPLOM.ViewModels;

[QueryProperty(nameof(Product), "Product")]
public partial class ProductReviewsViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] Product product;
    [ObservableProperty] ObservableCollection<Review> reviewsList = new();

    // Статистика
    [ObservableProperty] double averageRating;
    [ObservableProperty] int totalReviews;
    [ObservableProperty] bool isStatsVisible;

    // Прогресс бары
    [ObservableProperty] double prog5, prog4, prog3, prog2, prog1;
    [ObservableProperty] int count5, count4, count3, count2, count1;

    public ProductReviewsViewModel(DatabaseService db)
    {
        _db = db;
    }

    public async Task LoadReviewsAsync()
    {
        if (Product == null) return;

        var reviews = await _db.GetProductReviews(Product.Id);
        ReviewsList = new ObservableCollection<Review>(reviews);
        TotalReviews = reviews.Count;

        if (TotalReviews > 0)
        {
            AverageRating = System.Math.Round(reviews.Average(r => r.Rating), 1);

            Count5 = reviews.Count(r => r.Rating >= 5);
            Count4 = reviews.Count(r => r.Rating >= 4 && r.Rating < 5);
            Count3 = reviews.Count(r => r.Rating >= 3 && r.Rating < 4);
            Count2 = reviews.Count(r => r.Rating >= 2 && r.Rating < 3);
            Count1 = reviews.Count(r => r.Rating < 2);

            Prog5 = (double)Count5 / TotalReviews;
            Prog4 = (double)Count4 / TotalReviews;
            Prog3 = (double)Count3 / TotalReviews;
            Prog2 = (double)Count2 / TotalReviews;
            Prog1 = (double)Count1 / TotalReviews;
        }
    }

    [RelayCommand]
    void OpenStats() => IsStatsVisible = true;

    [RelayCommand]
    void CloseStats() => IsStatsVisible = false;
}