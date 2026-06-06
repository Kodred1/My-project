using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace DIPLOM.ViewModels;

public partial class RoleSelectionModel : ObservableObject
{
    public int RoleId { get; set; }
    [ObservableProperty] string name;
    [ObservableProperty] bool isSelected;
}

public partial class AdminManageUsersViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] ObservableCollection<User> usersList = new();
    [ObservableProperty] bool isRefreshing;

    // 📢 ШТОРКА 1: УПРАВЛЕНИЕ СУЩЕСТВУЮЩИМ ЮЗЕРОМ
    [ObservableProperty] bool isManageSheetVisible;
    [ObservableProperty] User selectedUser;
    [ObservableProperty] RoleSelectionModel selectedRoleObj;

    public ObservableCollection<RoleSelectionModel> AvailableRoles { get; } = new()
    {
        new() { RoleId = 1, Name = "Администратор", IsSelected = false },
        new() { RoleId = 2, Name = "Покупатель (Клиент)", IsSelected = false }
    };

    // 📢 ШТОРКА 2: ДОБАВЛЕНИЕ НОВОГО ЮЗЕРА
    [ObservableProperty] bool isAddUserSheetVisible;
    [ObservableProperty] string newLogin;
    [ObservableProperty] string newPassword;
    [ObservableProperty] string newRepeatPassword;

    public AdminManageUsersViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task LoadUsers()
    {
        IsRefreshing = true;
        try
        {
            var users = await _db.GetAllUsers();
            UsersList = new ObservableCollection<User>(users);
        }
        catch { }
        finally
        {
            IsRefreshing = false;
        }
    }

    // ЛОГИКА УПРАВЛЕНИЯ РОЛЯМИ
    [RelayCommand]
    public void OpenManageSheet(User user)
    {
        if (user == null) return;
        SelectedUser = user;
        foreach (var r in AvailableRoles)
        {
            r.IsSelected = (r.RoleId == user.RoleId);
            if (r.IsSelected) SelectedRoleObj = r;
        }
        IsManageSheetVisible = true;
    }

    [RelayCommand]
    public void CloseManageSheet()
    {
        IsManageSheetVisible = false;
        SelectedUser = null;
    }

    [RelayCommand]
    public void SelectRole(RoleSelectionModel selected)
    {
        foreach (var r in AvailableRoles) r.IsSelected = (r == selected);
        SelectedRoleObj = selected;
    }

    [RelayCommand]
    public async Task SaveRole()
    {
        if (SelectedUser == null || SelectedRoleObj == null) return;
        if (SelectedUser.RoleId == SelectedRoleObj.RoleId)
        {
            IsManageSheetVisible = false;
            return;
        }

        try
        {
            await _db.UpdateUserRole(SelectedUser.Id, SelectedRoleObj.RoleId);
            IsManageSheetVisible = false;
            await LoadUsers();
        }
        catch
        {
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось изменить роль", "ОК");
        }
    }

    [RelayCommand]
    public async Task DeleteUserAction()
    {
        if (SelectedUser == null) return;
        bool confirm = await Shell.Current.DisplayAlert("Удаление", $"Вы точно хотите удалить пользователя {SelectedUser.Login}?", "Удалить", "Отмена");
        if (!confirm) return;

        try
        {
            await _db.DeleteUser(SelectedUser.Id);
            IsManageSheetVisible = false;
            await LoadUsers();
        }
        catch
        {
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось удалить пользователя", "ОК");
        }
    }

    // ==========================================
    // 📢 ЛОГИКА ДОБАВЛЕНИЯ НОВОГО ПОЛЬЗОВАТЕЛЯ
    // ==========================================
    [RelayCommand]
    public void OpenAddUserSheet()
    {
        NewLogin = string.Empty;
        NewPassword = string.Empty;
        NewRepeatPassword = string.Empty;
        IsAddUserSheetVisible = true;
    }

    [RelayCommand]
    public void CloseAddUserSheet()
    {
        IsAddUserSheetVisible = false;
    }

    [RelayCommand]
    public async Task AddUser()
    {
        if (string.IsNullOrWhiteSpace(NewLogin) || string.IsNullOrWhiteSpace(NewPassword) || string.IsNullOrWhiteSpace(NewRepeatPassword))
        {
            await Shell.Current.DisplayAlert("Внимание", "Заполните все поля формы", "ОК");
            return;
        }

        if (NewPassword != NewRepeatPassword)
        {
            await Shell.Current.DisplayAlert("Внимание", "Введенные пароли не совпадают", "ОК");
            return;
        }

        try
        {
            var newUser = new User
            {
                Login = NewLogin.Trim(),
                Password = NewPassword,
                RoleId = 2, // По умолчанию создаем как клиента
                CreatedAt = DateTime.UtcNow
            };

            await _db.AdminCreateUser(newUser);

            IsAddUserSheetVisible = false;
            await LoadUsers(); // Перезагружаем список, чтобы увидеть нового юзера
        }
        catch
        {
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось создать пользователя. Логин уже занят.", "ОК");
        }
    }
}