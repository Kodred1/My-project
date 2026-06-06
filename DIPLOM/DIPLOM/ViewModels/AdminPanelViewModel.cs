using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DIPLOM.Models;
using DIPLOM.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace DIPLOM.ViewModels;

public partial class AdminPanelViewModel : BaseViewModel
{
    private readonly DatabaseService _databaseService;

    public ObservableCollection<Product> Products { get; set; } = new();

    [ObservableProperty]
    string name;

    [ObservableProperty]
    string description;

    // ИСПРАВЛЕНА ОШИБКА: Заменили double на decimal, как в модели Product
    [ObservableProperty]
    decimal price;

    [ObservableProperty]
    string image;

    [ObservableProperty]
    string category;

    [ObservableProperty]
    int quantity;

    public AdminPanelViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    [RelayCommand]
    async Task LoadProducts()
    {
        Products.Clear();
        var items = await _databaseService.GetProducts();

        foreach (var item in items)
        {
            Products.Add(item);
        }
    }

    [RelayCommand]
    async Task AddProduct()
    {
        var product = new Product
        {
            Name = Name,
            Description = Description,
            Price = Price, // Теперь тут decimal = decimal, ошибок нет!
            Image = Image,
            Category = Category,
            Quantity = Quantity
        };

        await _databaseService.AddProduct(product);
        await LoadProducts();
    }

    [RelayCommand]
    async Task DeleteProduct(Product product)
    {
        await _databaseService.DeleteProduct(product);
        await LoadProducts();
    }
    
}