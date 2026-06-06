using DIPLOM.ViewModels;

namespace DIPLOM.Views;

public partial class AdminPanelPage : ContentPage
{
    private AdminPanelViewModel _vm;

    public AdminPanelPage(AdminPanelViewModel vm)
    {
        InitializeComponent();

        BindingContext = vm;

        _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _vm.LoadProductsCommand.ExecuteAsync(null);
    }
}