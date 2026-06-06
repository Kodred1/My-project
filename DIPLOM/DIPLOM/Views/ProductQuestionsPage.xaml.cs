using DIPLOM.ViewModels;
namespace DIPLOM.Views;

public partial class ProductQuestionsPage : ContentPage
{
    private readonly ProductQuestionsViewModel _vm;
    public ProductQuestionsPage(ProductQuestionsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadQuestionsAsync();
    }
}