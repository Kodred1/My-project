using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace DIPLOM.ViewModels;

// 📢 УМНАЯ МОДЕЛЬ ДЛЯ ПРЕМИУМ-КНОПОК
public partial class ModerationReasonModel : ObservableObject
{
    public int Id { get; set; }
    [ObservableProperty] string text;
    [ObservableProperty] bool isSelected;
}

public partial class AdminAnswerQuestionsViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty]
    ObservableCollection<Question> questionsList = new();

    [ObservableProperty]
    bool isRefreshing;

    // Список причин в виде объектов
    public ObservableCollection<ModerationReasonModel> ModerationReasons { get; } = new()
    {
        new() { Id = 1, Text = "Нецензурная лексика", IsSelected = false },
        new() { Id = 2, Text = "Спам / Реклама", IsSelected = false },
        new() { Id = 3, Text = "Оскорбления", IsSelected = false },
        new() { Id = 4, Text = "Флуд / Не по теме", IsSelected = false }
    };

    [ObservableProperty] bool isModerationSheetVisible;
    [ObservableProperty] Question selectedQuestionForModeration;
    [ObservableProperty] ModerationReasonModel selectedReasonObj;

    [ObservableProperty] bool isAnswerSheetVisible;
    [ObservableProperty] Question selectedQuestionForAnswer;
    [ObservableProperty] string answerInput;

    public AdminAnswerQuestionsViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task LoadQuestions()
    {
        IsRefreshing = true;
        try
        {
            var questions = await _db.GetAllQuestions();
            QuestionsList = new ObservableCollection<Question>(questions);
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
    public void OpenAnswerSheet(Question q)
    {
        if (q == null) return;
        SelectedQuestionForAnswer = q;
        AnswerInput = q.AnswerText;
        IsAnswerSheetVisible = true;
    }

    [RelayCommand]
    public void CloseAnswerSheet()
    {
        IsAnswerSheetVisible = false;
        SelectedQuestionForAnswer = null;
        AnswerInput = string.Empty;
    }

    [RelayCommand]
    public async Task SubmitAnswer()
    {
        if (SelectedQuestionForAnswer == null || string.IsNullOrWhiteSpace(AnswerInput)) return;

        try
        {
            await _db.AnswerQuestion(SelectedQuestionForAnswer.Id, AnswerInput.Trim());
            IsAnswerSheetVisible = false;
            await LoadQuestions();
        }
        catch { }
        finally
        {
            SelectedQuestionForAnswer = null;
            AnswerInput = string.Empty;
        }
    }

    // ==========================================
    // ЛОГИКА УДАЛЕНИЯ (КНОПКИ-РАДИО)
    // ==========================================
    [RelayCommand]
    public void OpenModerationSheet(Question q)
    {
        if (q == null) return;
        SelectedQuestionForModeration = q;

        // Сбрасываем выбор кнопок при открытии
        foreach (var r in ModerationReasons) r.IsSelected = false;
        SelectedReasonObj = null;

        IsModerationSheetVisible = true;
    }

    [RelayCommand]
    public void CloseModerationSheet()
    {
        IsModerationSheetVisible = false;
        SelectedQuestionForModeration = null;
    }

    // 📢 ИМЕННО ТУТ КНОПКИ "ПРОЖИМАЮТСЯ"
    [RelayCommand]
    public void SelectModerationReason(ModerationReasonModel selected)
    {
        foreach (var r in ModerationReasons)
        {
            r.IsSelected = (r == selected); // Включаем нужную, выключаем остальные
        }
        SelectedReasonObj = selected;
    }

    [RelayCommand]
    public async Task ConfirmModeration()
    {
        if (SelectedQuestionForModeration == null || SelectedReasonObj == null)
        {
            await Shell.Current.DisplayAlert("Внимание", "Выберите причину удаления из списка", "ОК");
            return;
        }

        bool confirm = await Shell.Current.DisplayAlert("Подтверждение", $"Точно удалить вопрос по причине:\n\n«{SelectedReasonObj.Text}»?", "Да", "Нет");
        if (!confirm) return;

        try
        {
            await _db.DeleteQuestionWithReason(SelectedQuestionForModeration.Id, SelectedReasonObj.Id);

            IsModerationSheetVisible = false;
            await LoadQuestions();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось удалить вопрос. Проверьте сервер.", "ОК");
        }
        finally
        {
            SelectedQuestionForModeration = null;
        }
    }
}