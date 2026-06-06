using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using Microsoft.Maui.Controls;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace DIPLOM.ViewModels;

public partial class AdminManagePvzViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] ObservableCollection<Pvz> pvzList = new();
    [ObservableProperty] bool isRefreshing;

    // Шторка добавления
    [ObservableProperty] bool isAddSheetVisible;
    [ObservableProperty] string newAddress;
    [ObservableProperty] string newWorkingHours;

    public AdminManagePvzViewModel(DatabaseService db)
    {
        _db = db;
    }

    [RelayCommand]
    public async Task LoadPvzs()
    {
        IsRefreshing = true;
        try
        {
            var pvzs = await _db.GetAllPvzs();
            PvzList = new ObservableCollection<Pvz>(pvzs);
        }
        catch { }
        finally { IsRefreshing = false; }
    }

    [RelayCommand]
    public void OpenAddSheet()
    {
        NewAddress = string.Empty;
        NewWorkingHours = string.Empty;
        IsAddSheetVisible = true;
    }

    [RelayCommand]
    public void CloseAddSheet() => IsAddSheetVisible = false;

    [RelayCommand]
    public async Task SavePvz()
    {
        if (string.IsNullOrWhiteSpace(NewAddress) || string.IsNullOrWhiteSpace(NewWorkingHours))
        {
            await Shell.Current.DisplayAlert("Внимание", "Заполните адрес и время работы", "ОК");
            return;
        }

        try
        {
            var pvz = new Pvz { Address = NewAddress.Trim(), WorkingHours = NewWorkingHours.Trim(), IsActive = true };
            await _db.AddPvz(pvz);
            IsAddSheetVisible = false;
            await LoadPvzs();
        }
        catch
        {
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось добавить ПВЗ", "ОК");
        }
    }

    [RelayCommand]
    public async Task DeletePvz(Pvz pvz)
    {
        if (pvz == null) return;
        bool confirm = await Shell.Current.DisplayAlert("Удаление", "Точно удалить этот пункт выдачи?", "Да", "Нет");
        if (!confirm) return;

        try
        {
            await _db.DeletePvz(pvz.Id);
            await LoadPvzs();
        }
        catch
        {
            await Shell.Current.DisplayAlert("Ошибка", "Не удалось удалить ПВЗ", "ОК");
        }
    }
}