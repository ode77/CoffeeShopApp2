using CoffeeShopApp2.ViewModels;

namespace CoffeeShopApp2.Views
{
    public partial class SplashPage : ContentPage
    {
        private readonly SplashViewModel _viewModel;

        public SplashPage(SplashViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.InitializeAsync();
        }
    }
}
