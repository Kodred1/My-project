using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Controls;

namespace DIPLOM.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] string login;
    [ObservableProperty] string password;
    [ObservableProperty] string errorMessage;
    [ObservableProperty] bool hasError;
    [ObservableProperty] bool isLoginTab = true;
    [ObservableProperty] bool isRegisterTab = false;

    // 📢 ПРАВИЛЬНОЕ МЕСТО ДЛЯ ЛОГИКИ ПАРОЛЯ
    [ObservableProperty] bool isPasswordHidden = true;
    [ObservableProperty] string lockIcon = "🔒";

    public LoginViewModel(DatabaseService db) => _db = db;

    public void Init()
    {
        IsLoginTab = !SessionManager.Instance.ReturnToRegister;
        IsRegisterTab = SessionManager.Instance.ReturnToRegister;
        Login = Password = ErrorMessage = string.Empty;
        HasError = false;
        IsPasswordHidden = true;
        LockIcon = "🔒";
    }

    [RelayCommand] void SwitchToLogin() { IsLoginTab = true; IsRegisterTab = false; HasError = false; }
    [RelayCommand] void SwitchToRegister() { IsLoginTab = false; IsRegisterTab = true; HasError = false; }

    // 📢 КОМАНДА ПЕРЕКЛЮЧЕНИЯ ЗАМКА
    [RelayCommand]
    void TogglePassword()
    {
        IsPasswordHidden = !IsPasswordHidden;
        LockIcon = IsPasswordHidden ? "🔒" : "🔓";
    }

    [RelayCommand]
    async Task LoginUser()
    {
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введите логин и пароль"; HasError = true; return;
        }

        try
        {
            var user = await _db.Login(Login, Password);
            if (user == null) { ErrorMessage = "Неверный логин или пароль"; HasError = true; return; }

            SessionManager.Instance.CurrentUser = user;
            Preferences.Default.Set("UserId", user.Id);
            Preferences.Default.Set("UserLogin", user.Login);
            Preferences.Default.Set("UserRole", user.Role?.Name ?? "Client");
            HasError = false;

            await Shell.Current.DisplayAlert("Успех", $"С возвращением, {user.Login}!", "ОК");
            await Shell.Current.GoToAsync("..");
        }
        catch (System.Exception ex) { ErrorMessage = $"Ошибка сети: {ex.Message}"; HasError = true; }
    }

    [RelayCommand]
    async Task RegisterUser()
    {
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введите логин и пароль"; HasError = true; return;
        }
        if (Password.Length < 4)
        {
            ErrorMessage = "Пароль минимум 4 символа"; HasError = true; return;
        }

        try
        {
            bool exists = await _db.IsLoginExists(Login);
            if (exists) { ErrorMessage = "Логин уже занят"; HasError = true; return; }

            await _db.Register(new User { Login = Login, Password = Password, RoleId = 2 });
            var user = await _db.Login(Login, Password);

            if (user != null)
            {
                SessionManager.Instance.CurrentUser = user;
                Preferences.Default.Set("UserId", user.Id);
                Preferences.Default.Set("UserLogin", user.Login);
                Preferences.Default.Set("UserRole", user.Role?.Name ?? "Client");
                HasError = false;

                await Shell.Current.DisplayAlert("Успех", "Регистрация прошла успешно!", "ОК");
                await Shell.Current.GoToAsync("..");
            }
            else { ErrorMessage = "Ошибка при входе после регистрации"; HasError = true; }
        }
        catch (System.Exception ex) { ErrorMessage = $"Ошибка сети: {ex.Message}"; HasError = true; }
    }
}