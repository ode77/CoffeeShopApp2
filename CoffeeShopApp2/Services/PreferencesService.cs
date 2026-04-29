namespace CoffeeShopApp2.Services
{
    public class PreferencesService
    {
        private const string CustomerNameKey = "customer_name";
        private const string PhoneNumberKey = "phone_number";

        public void SaveCustomerInfo(string customerName, string phoneNumber)
        {
            Preferences.Set(CustomerNameKey, customerName);
            Preferences.Set(PhoneNumberKey, phoneNumber);
        }

        public string GetCustomerName()
        {
            return Preferences.Get(CustomerNameKey, "SHEYI ODELEYE");
        }

        public string GetPhoneNumber()
        {
            return Preferences.Get(PhoneNumberKey, "0852341386");
        }
    }
}
