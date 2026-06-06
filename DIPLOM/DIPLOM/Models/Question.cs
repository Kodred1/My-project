using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace DIPLOM.Models;

// Теперь класс умеет мгновенно обновлять интерфейс при смене цифр
public partial class Question : ObservableObject
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; }
    public string Text { get; set; }
    public DateTime Date { get; set; }
    public string AnswerText { get; set; }
    public DateTime? AnswerDate { get; set; }

    [ObservableProperty] int likes;
    [ObservableProperty] int dislikes;

    // Локальная память: 1 это лайк, -1 это дизлайк, 0 это ничего
    [ObservableProperty] int userVote;

    public bool HasAnswer => !string.IsNullOrEmpty(AnswerText);
}