using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace DIPLOM.ViewModels;

public partial class MyReviewsViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] ObservableCollection<Product> awaitingProducts = new();
    [ObservableProperty] ObservableCollection<Review> myReviews = new();

    [ObservableProperty] bool isAwaitingActive = true;
    [ObservableProperty] bool isMyReviewsActive = false;

    public MyReviewsViewModel(DatabaseService db)
    {
        _db = db;
    }

    // ИСПРАВЛЕННАЯ ОШИБКА: Добавлен метод LoadDataAsync
    public async Task LoadDataAsync()
    {
        var awaiting = await _db.GetProductsAwaitingReview();
        AwaitingProducts = new ObservableCollection<Product>(awaiting);

        var reviews = await _db.GetUserReviews();
        MyReviews = new ObservableCollection<Review>(reviews);
    }

    [RelayCommand]
    void SwitchTab(string tabName)
    {
        if (tabName == "Awaiting")
        {
            IsAwaitingActive = true;
            IsMyReviewsActive = false;
        }
        else
        {
            IsAwaitingActive = false;
            IsMyReviewsActive = true;
        }
    }

    [RelayCommand]
    async Task GoToLeaveReview(Product p)
    {
        if (p == null) return;
        var parameters = new Dictionary<string, object> { { "ProductToReview", p } };
        await Shell.Current.GoToAsync("LeaveReviewPage", parameters);
    }
}