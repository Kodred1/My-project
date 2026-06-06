using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using System.Threading.Tasks;

namespace DIPLOM.ViewModels;

public partial class ProfileViewModel : BaseViewModel
{
    [ObservableProperty]
    private bool isLoggedIn;

    [ObservableProperty]
    private bool isGuest;

    [ObservableProperty]
    private bool isAdmin;

    [ObservableProperty]
    private string login;

    [ObservableProperty]
    private string role;

    public ProfileViewModel()
    {
        Refresh();
    }

    // 📢 ВОТ ТОТ САМЫЙ МЕТОД REFRESH, ИЗ-ЗА КОТОРОГО БЫЛА ОШИБКА
    public void Refresh()
    {
        int userId = Preferences.Default.Get("UserId", 0);
        string currentLogin = Preferences.Default.Get("UserLogin", "");
        string currentRole = Preferences.Default.Get("UserRole", "Покупатель");

        if (userId > 0)
        {
            IsLoggedIn = true;
            IsGuest = false;
            Login = currentLogin;
            Role = currentRole;

            // Если роль Админ, открываем доступ к панели
            IsAdmin = (currentRole == "Администратор" || currentRole == "Admin");
        }
        else
        {
            IsLoggedIn = false;
            IsGuest = true;
            IsAdmin = false;
            Login = string.Empty;
            Role = string.Empty;
        }
    }

    // ==========================================
    // ОСНОВНЫЕ КОМАНДЫ ПРОФИЛЯ
    // ==========================================

    [RelayCommand]
    private async Task Logout()
    {
        Preferences.Default.Remove("UserId");
        Preferences.Default.Remove("UserLogin");
        Preferences.Default.Remove("UserRole");

        Refresh(); // Сразу обновляем экран после выхода
    }

    [RelayCommand]
    private async Task GoToLogin()
    {
        await Shell.Current.GoToAsync("LoginPage");
    }

    [RelayCommand]
    private async Task GoToFavorites()
    {
        await Shell.Current.GoToAsync("//FavoritesPage");
    }

    [RelayCommand]
    private async Task GoToPurchases()
    {
        await Shell.Current.GoToAsync("PurchasesPage");
    }

    [RelayCommand]
    private async Task GoToMyReviews()
    {
        await Shell.Current.GoToAsync("MyReviewsPage");
    }

    // ==========================================
    // КОМАНДЫ ПАНЕЛИ АДМИНИСТРАТОРА
    // ==========================================

    [RelayCommand]
    private async Task AdminAddProduct()
    {
        await Shell.Current.GoToAsync("AdminAddProductPage");
    }

    [RelayCommand]
    private async Task AdminManageOrders()
    {
        await Shell.Current.GoToAsync("AdminManageOrdersPage");
    }

    [RelayCommand]
    private async Task AdminAnswerQuestions()
    {
        await Shell.Current.GoToAsync("AdminAnswerQuestionsPage");
    }

    [RelayCommand]
    private async Task AdminModerateReviews()
    {
        await Shell.Current.GoToAsync("AdminModerateReviewsPage");
    }

    [RelayCommand]
    private async Task AdminManageUsers()
    {
        await Shell.Current.GoToAsync("AdminManageUsersPage");
    }

    [RelayCommand]
    private async Task AdminManagePvz()
    {
        await Shell.Current.GoToAsync("AdminManagePvzPage");
    }
}