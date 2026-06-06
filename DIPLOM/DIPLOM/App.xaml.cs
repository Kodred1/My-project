using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage; // Обязательно для работы с памятью

namespace DIPLOM;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // === МАГИЯ ЗДЕСЬ: Очищаем данные юзера при каждом запуске приложения ===
        Preferences.Default.Remove("UserId");
        Preferences.Default.Remove("UserLogin");
        Preferences.Default.Remove("UserRole");

        // После очистки запускаем главный интерфейс
        MainPage = new AppShell();
    }
}