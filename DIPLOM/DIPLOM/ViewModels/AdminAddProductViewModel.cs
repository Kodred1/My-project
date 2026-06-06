using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DIPLOM.ViewModels;

public partial class AdminAddProductViewModel : BaseViewModel
{
    private readonly DatabaseService _db;

    [ObservableProperty] string name;
    [ObservableProperty] string priceText;
    [ObservableProperty] string quantityText;
    [ObservableProperty] string imageUrl;
    [ObservableProperty] string description;

    [ObservableProperty] string errorMessage;
    [ObservableProperty] bool hasError;

    public List<string> CategoryList { get; } = new()
    {
        "Приманки",
        "Удилища",
        "Катушки",
        "Лески и шнуры",
        "Экипировка",
        "Аксессуары"
    };

    [ObservableProperty] string selectedCategory;

    // 📢 ВИДИМОСТЬ ШТОРКИ (По умолчанию false - закрыта)
    [ObservableProperty] bool isCategoryPickerVisible = false;

    public AdminAddProductViewModel(DatabaseService db)
    {
        _db = db;
    }

    // 📢 КОМАНДЫ ДЛЯ ШТОРКИ (Теперь они на месте!)
    [RelayCommand]
    public void ShowCategoryPicker() => IsCategoryPickerVisible = true;

    [RelayCommand]
    public void CloseCategoryPicker() => IsCategoryPickerVisible = false;

    [RelayCommand]
    public void SelectCategory(string category)
    {
        SelectedCategory = category;
        IsCategoryPickerVisible = false;
    }

    [RelayCommand]
    public async Task SaveProduct()
    {
        HasError = false;
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(SelectedCategory) || string.IsNullOrWhiteSpace(PriceText))
        {
            ErrorMessage = "Заполните обязательные поля: Название, Категория, Цена";
            HasError = true;
            return;
        }

        if (!decimal.TryParse(PriceText.Replace(".", ","), out decimal price))
        {
            ErrorMessage = "Цена должна быть числом";
            HasError = true;
            return;
        }

        int qty = 1;
        if (!string.IsNullOrWhiteSpace(QuantityText) && !int.TryParse(QuantityText, out qty))
        {
            ErrorMessage = "Количество должно быть целым числом";
            HasError = true;
            return;
        }

        int catId = CategoryList.IndexOf(SelectedCategory) + 1;

        var newProduct = new Product
        {
            Name = Name.Trim(),

            // 📢 ФИКС 400 ОШИБКИ
            Category = null,
            CategoryId = catId,

            Price = price,
            Quantity = qty,
            Image = string.IsNullOrWhiteSpace(ImageUrl) ? "default_item.png" : ImageUrl.Trim(),
            Description = string.IsNullOrWhiteSpace(Description) ? "Описание отсутствует" : Description.Trim(),
            IsActive = true,
            Rating = 0.0,
            ReviewsCount = 0
        };

        try
        {
            await _db.AddProduct(newProduct);
            await Shell.Current.DisplayAlert("Успех", "Новый товар успешно добавлен в каталог!", "ОК");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Ошибка сервера: {ex.Message}";
            HasError = true;
        }
    }
}