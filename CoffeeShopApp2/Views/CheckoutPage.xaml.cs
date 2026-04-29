using CoffeeShopApp2.ViewModels;

namespace CoffeeShopApp2.Views
{
    public partial class CheckoutPage : ContentPage
    {
        private readonly CheckoutViewModel _viewModel;

        public CheckoutPage(CheckoutViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _viewModel.OnAppearing();
        }
    }
}
