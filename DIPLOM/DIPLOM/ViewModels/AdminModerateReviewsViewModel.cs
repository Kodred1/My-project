using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace DIPLOM.ViewModels;

public partial class AdminModerateReviewsViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty]
    ObservableCollection<Review> reviewsList = new();

    [ObservableProperty]
    bool isRefreshing;

    // Список причин удаления отзыва
    public ObservableCollection<ModerationReasonModel> ModerationReasons { get; } = new()
    {
        new() { Id = 1, Text = "Накрутка / Фейк", IsSelected = false },
        new() { Id = 2, Text = "Нецензурная лексика", IsSelected = false },
        new() { Id = 3, Text = "Спам / Реклама", IsSelected = false },
        new() { Id = 4, Text = "Оскорбление магазина", IsSelected = false }
    };

    // Шторка модерации
    [ObservableProperty] bool isModerationSheetVisible;
    [ObservableProperty] Review selectedReviewForModeration;
    [ObservableProperty] ModerationReasonModel selectedReasonObj;

    // Шторка ответа
    [ObservableProperty] bool isAnswerSheetVisible;
    [ObservableProperty] Review selectedReviewForAnswer;
    [ObservableProperty] string answerInput;

    public AdminModerateReviewsViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task LoadReviews()
    {
        IsRefreshing = true;
        try
        {
            var reviews = await _db.GetAllReviews();
            ReviewsList = new ObservableCollection<Review>(reviews);
        }
        catch { }
        finally
        {
            IsRefreshing = false;
        }
    }

    // ==========================================
    // ЛОГИКА ОТВЕТА
    // ==========================================
    [RelayCommand]
    public void OpenAnswerSheet(Review r)
    {
        if (r == null) return;
        SelectedReviewForAnswer = r;
        AnswerInput = r.AdminAnswer; // Подгружаем старый ответ, если был
        IsAnswerSheetVisible = true;
    }

    [RelayCommand]
    public void CloseAnswerSheet()
    {
        IsAnswerSheetVisible = false;
        SelectedReviewForAnswer = null;
        AnswerInput = string.Empty;
    }

    [RelayCommand]
    public async Task SubmitAnswer()
    {
        if (SelectedReviewForAnswer == null || string.IsNullOrWhiteSpace(AnswerInput)) return;

        try
        {
            await _db.AnswerReview(SelectedReviewForAnswer.Id, AnswerInput.Trim());
            IsAnswerSheetVisible = false;
            await LoadReviews();
        }
        catch { }
        finally
        {
            SelectedReviewForAnswer = null;
            AnswerInput = string.Empty;
        }
    }

    // ==========================================
    // ЛОГИКА УДАЛЕНИЯ 
    // ==========================================
    [RelayCommand]
    public void OpenModerationSheet(Review r)
    {
        if (r == null) return;
        SelectedReviewForModeration = r;

        foreach (var reason in ModerationReasons) reason.IsSelected = false;
        SelectedReasonObj = null;

        IsModerationSheetVisible = true;
    }

    [RelayCommand]
    public void CloseModerationSheet()
    {
        IsModerationSheetVisible = false;
        SelectedReviewForModeration = null;
    }

    [RelayCommand]
    public void SelectModerationReason(ModerationReasonModel selected)
    {
        foreach (var r in ModerationReasons) r.IsSelected = (r == selected);
        SelectedReasonObj = selected;
    }

    [RelayCommand]
    public async Task ConfirmModeration()
    {
        if (SelectedReviewForModeration == null || SelectedReasonObj == null)
        {
            await Shell.Current.DisplayAlert("Внимание", "Выберите причину удаления отзыва", "ОК");
            return;
        }

        bool confirm = await Shell.Current.DisplayAlert("Подтверждение", $"Точно удалить отзыв по причине:\n\n«{SelectedReasonObj.Text}»?", "Да", "Нет");
        if (!confirm) return;

        try
        {
            await _db.DeleteReview(SelectedReviewForModeration.Id);
            IsModerationSheetVisible = false;
            await LoadReviews();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось удалить отзыв.", "ОК");
        }
        finally
        {
            SelectedReviewForModeration = null;
        }
    }
}