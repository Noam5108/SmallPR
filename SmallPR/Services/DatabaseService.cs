using SQLite;
using SmallPR.Models;
namespace SmallPR.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    private async Task Init()
    {
        if (_database != null)
            return;

        string path = Path.Combine(FileSystem.AppDataDirectory, "smallpr.db3");
        _database = new SQLiteAsyncConnection(path);

        await _database.CreateTableAsync<User>();
        await _database.CreateTableAsync<Adventure>();
        await _database.CreateTableAsync<SavedAdventure>();
        await _database.CreateTableAsync<Quest>();
    }

    public async Task AddUserAsync(User user)
    {
        await Init();
        await _database!.InsertAsync(user);
    }

    public async Task<User?> LoginAsync(string email, string password)
    {
        await Init();
        return await _database!.Table<User>()
            .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);
    }

    public async Task AddAdventureAsync(Adventure adventure)
    {
        await Init();
        await _database!.InsertAsync(adventure);
    }

    public async Task<List<Adventure>> GetAdventuresAsync()
    {
        await Init();
        return await _database!.Table<Adventure>().ToListAsync();
    }
}