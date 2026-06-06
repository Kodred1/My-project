using DIPLOM.ViewModels;
namespace DIPLOM.Views;

public partial class ProductReviewsPage : ContentPage
{
    private readonly ProductReviewsViewModel _vm;
    public ProductReviewsPage(ProductReviewsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadReviewsAsync();
    }
}