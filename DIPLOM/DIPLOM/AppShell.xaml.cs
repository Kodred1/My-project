using DIPLOM.Views;

namespace DIPLOM;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("ProductDetailPage", typeof(ProductDetailPage));

        Routing.RegisterRoute("LoginPage", typeof(LoginPage));

        Routing.RegisterRoute("MyReviewsPage", typeof(MyReviewsPage));

        Routing.RegisterRoute("LeaveReviewPage", typeof(LeaveReviewPage));

        Routing.RegisterRoute("ProductQuestionsPage", typeof(Views.ProductQuestionsPage));

        Routing.RegisterRoute("CheckoutPage", typeof(Views.CheckoutPage));

        Routing.RegisterRoute("ProductReviewsPage", typeof(Views.ProductReviewsPage));

        Routing.RegisterRoute("PurchasesPage", typeof(Views.PurchasesPage));

        Routing.RegisterRoute("AdminAddProductPage", typeof(AdminAddProductPage));


        Routing.RegisterRoute("AdminManageOrdersPage", typeof(AdminManageOrdersPage));

        Routing.RegisterRoute("AdminAnswerQuestionsPage", typeof(AdminAnswerQuestionsPage));

        Routing.RegisterRoute("AdminModerateReviewsPage", typeof(AdminModerateReviewsPage));

        Routing.RegisterRoute("AdminManageUsersPage", typeof(AdminManageUsersPage));

        Routing.RegisterRoute("AdminManagePvzPage", typeof(DIPLOM.Views.AdminManagePvzPage));
    }
}