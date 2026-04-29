using SQLite;
using CoffeeShopApp2.Models;

namespace CoffeeShopApp2.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        private async Task InitAsync()
        {
            if (_database != null)
                return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "coffeeshop.db");
            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTableAsync<Order>();
        }

        public async Task<int> SaveOrderAsync(Order order)
        {
            await InitAsync();
            return await _database!.InsertAsync(order);
        }

        public async Task<List<Order>> GetTodaysOrdersAsync()
        {
            await InitAsync();
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            
            return await _database!.Table<Order>()
                .Where(o => o.OrderDate >= today && o.OrderDate < tomorrow)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<List<Order>> GetAllOrdersAsync()
        {
            await InitAsync();
            return await _database!.Table<Order>()
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }
    }
}
