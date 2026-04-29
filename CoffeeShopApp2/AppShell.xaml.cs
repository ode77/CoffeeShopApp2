using CoffeeShopApp2.Views;

namespace CoffeeShopApp2
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("CategoryPage", typeof(CategoryPage));
            Routing.RegisterRoute("CartPage", typeof(CartPage));
            Routing.RegisterRoute("CheckoutPage", typeof(CheckoutPage));
            Routing.RegisterRoute("OrderHistoryPage", typeof(OrderHistoryPage));
        }
    }
}
