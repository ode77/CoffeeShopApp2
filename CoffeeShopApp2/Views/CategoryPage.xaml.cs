using CoffeeShopApp2.ViewModels;

namespace CoffeeShopApp2.Views
{
    public partial class CategoryPage : ContentPage
    {
        public CategoryPage(CategoryViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
