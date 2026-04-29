using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CoffeeShopApp2.ViewModels
{
    public partial class SplashViewModel : ObservableObject
    {
        [RelayCommand]
        private async Task NavigateToLogin()
        {
            await Shell.Current.GoToAsync("//LoginPage");
        }

        public async Task InitializeAsync()
        {
            await Task.Delay(2000);
            await NavigateToLogin();
        }
    }
}
