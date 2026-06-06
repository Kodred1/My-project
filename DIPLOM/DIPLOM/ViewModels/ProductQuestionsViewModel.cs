using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Controls;

namespace DIPLOM.ViewModels;

[QueryProperty(nameof(Product), "Product")]
public partial class ProductQuestionsViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] Product product;
    [ObservableProperty] ObservableCollection<Question> questionsList = new();

    [ObservableProperty] bool isAskVisible;
    [ObservableProperty] string newQuestionText;

    public ProductQuestionsViewModel(DatabaseService db) => _db = db;

    public async Task LoadQuestionsAsync()
    {
        if (Product == null) return;
        var q = await _db.GetProductQuestions(Product.Id);
        QuestionsList = new ObservableCollection<Question>(q);
    }

    [RelayCommand]
    async Task OpenAsk()
    {
        // ПРОВЕРКА НА ГОСТЯ: Если не авторизован, шторка не откроется
        int userId = Preferences.Default.Get("UserId", 0);
        if (userId == 0)
        {
            await Shell.Current.DisplayAlert("Внимание", "Только авторизованные пользователи могут задавать вопросы. Пожалуйста, войдите в профиль.", "ОК");
            return;
        }
        IsAskVisible = true;
    }

    [RelayCommand] void CloseAsk() => IsAskVisible = false;

    [RelayCommand]
    async Task SubmitQuestion()
    {
        if (string.IsNullOrWhiteSpace(NewQuestionText)) return;

        var q = new Question
        {
            ProductId = Product.Id,
            UserName = Preferences.Default.Get("UserLogin", "Покупатель"),
            Text = NewQuestionText
        };

        await _db.AddQuestion(q);
        NewQuestionText = string.Empty;
        IsAskVisible = false;

        await LoadQuestionsAsync();
    }

    [RelayCommand]
    async Task Vote(Question q)
    {
        // ПРОВЕРКА НА ГОСТЯ
        int userId = Preferences.Default.Get("UserId", 0);
        if (userId == 0)
        {
            await Shell.Current.DisplayAlert("Внимание", "Войдите в аккаунт, чтобы оценивать вопросы.", "ОК");
            return;
        }

        if (q == null || q.UserVote == 1) return;

        if (q.UserVote == -1) q.Dislikes--;

        q.Likes++;
        q.UserVote = 1; // Устанавливаем статус "Лайк" (включит зеленый цвет)

        await _db.VoteQuestion(q.Id, 1);
    }

    [RelayCommand]
    async Task VoteDown(Question q)
    {
        // ПРОВЕРКА НА ГОСТЯ
        int userId = Preferences.Default.Get("UserId", 0);
        if (userId == 0)
        {
            await Shell.Current.DisplayAlert("Внимание", "Войдите в аккаунт, чтобы оценивать вопросы.", "ОК");
            return;
        }

        if (q == null || q.UserVote == -1) return;

        if (q.UserVote == 1) q.Likes--;

        q.Dislikes++;
        q.UserVote = -1; // Устанавливаем статус "Дизлайк" (включит красный цвет)

        await _db.VoteQuestion(q.Id, -1);
    }
}