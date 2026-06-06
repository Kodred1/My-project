using DIPLOM.Services;
using DIPLOM.ViewModels;
using DIPLOM.Views;
using CommunityToolkit.Maui;

namespace DIPLOM;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        builder.Services.AddSingleton<DatabaseService>();

        // Синглтоны — главные страницы
        builder.Services.AddSingleton<CatalogViewModel>();
        builder.Services.AddSingleton<CartViewModel>();
        builder.Services.AddSingleton<FavoritesViewModel>();
        builder.Services.AddSingleton<ProfileViewModel>();
        builder.Services.AddSingleton<AdminPanelViewModel>();

        builder.Services.AddSingleton<CatalogPage>();
        builder.Services.AddSingleton<CartPage>();
        builder.Services.AddSingleton<FavoritesPage>();
        builder.Services.AddSingleton<ProfilePage>();
        builder.Services.AddSingleton<AdminPanelPage>();

        builder.Services.AddTransient<AdminAddProductViewModel>();
        builder.Services.AddTransient<AdminAddProductPage>();

        builder.Services.AddTransient<Views.PurchasesPage>();
        builder.Services.AddTransient<ViewModels.PurchasesViewModel>();

        builder.Services.AddTransient<Views.ProductReviewsPage>();
        builder.Services.AddTransient<ViewModels.ProductReviewsViewModel>();

        builder.Services.AddTransient<Views.ProductQuestionsPage>();
        builder.Services.AddTransient<ViewModels.ProductQuestionsViewModel>();

        builder.Services.AddTransient<Views.CheckoutPage>();
        builder.Services.AddTransient<ViewModels.CheckoutViewModel>();

        // Найди этот блок в MauiProgram.cs и добавь новые страницы:

        builder.Services.AddTransient<Views.MyReviewsPage>();
        builder.Services.AddTransient<ViewModels.MyReviewsViewModel>();

        builder.Services.AddTransient<Views.LeaveReviewPage>();
        builder.Services.AddTransient<ViewModels.LeaveReviewViewModel>();

        builder.Services.AddTransient<DIPLOM.ViewModels.AdminManageOrdersViewModel>();
        builder.Services.AddTransient<DIPLOM.Views.AdminManageOrdersPage>();

        builder.Services.AddTransient<DIPLOM.ViewModels.AdminAnswerQuestionsViewModel>();
        builder.Services.AddTransient<DIPLOM.Views.AdminAnswerQuestionsPage>();

        builder.Services.AddTransient<DIPLOM.ViewModels.AdminManageUsersViewModel>();
        builder.Services.AddTransient<DIPLOM.Views.AdminManageUsersPage>();

        builder.Services.AddTransient<DIPLOM.ViewModels.AdminManagePvzViewModel>();
        builder.Services.AddTransient<DIPLOM.Views.AdminManagePvzPage>();

        builder.Services.AddTransient<DIPLOM.ViewModels.AdminModerateReviewsViewModel>();
        builder.Services.AddTransient<DIPLOM.Views.AdminModerateReviewsPage>();

        // Transient — страницы навигации
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<ProductDetailViewModel>();
        builder.Services.AddTransient<ProductDetailPage>();

        return builder.Build();
    }
}