using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CoffeeShopApp2.Services;

namespace CoffeeShopApp2.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly PreferencesService _preferencesService;

        public LoginViewModel(PreferencesService preferencesService)
        {
            _preferencesService = preferencesService;
            CustomerName = _preferencesService.GetCustomerName();
            PhoneNumber = _preferencesService.GetPhoneNumber();
        }

        [ObservableProperty]
        private string customerName = "SHEYI ODELEYE";

        [ObservableProperty]
        private string phoneNumber = "0852341386";

        [RelayCommand]
        private async Task Login()
        {
            if (string.IsNullOrWhiteSpace(CustomerName) || string.IsNullOrWhiteSpace(PhoneNumber))
            {
                await Shell.Current.DisplayAlert("Error", "Please enter both name and phone number", "OK");
                return;
            }

            _preferencesService.SaveCustomerInfo(CustomerName, PhoneNumber);

            await Shell.Current.GoToAsync("//MainPage");
        }
    }
}
