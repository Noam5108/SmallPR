using System.Windows.Input;
using SmallPR.Models;
using SmallPR.Services;

namespace SmallPR.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly DatabaseService _database;

    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string Password { get; set; } = "";

    private string _message = "";
    public string Message
    {
        get => _message;
        set
        {
            _message = value;
            OnPropertyChanged();
        }
    }

    public ICommand RegisterCommand { get; }

    public RegisterViewModel(DatabaseService database)
    {
        _database = database;

        RegisterCommand = new Command(async () =>
        {
            User user = new User
            {
                Username = Username,
                Email = Email,
                Password = Password,
                CreatedAt = DateTime.Now
            };

            await _database.AddUserAsync(user);
            Message = "נרשמת בהצלחה";
        });
    }
}