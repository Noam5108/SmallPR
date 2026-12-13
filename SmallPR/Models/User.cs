using SQLite;
namespace SmallPR.Models;

[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    [NotNull, Unique, MaxLength(50)]
    public string Username { get; set; } = string.Empty;
    
    [NotNull, Unique, MaxLength(100)]
    public string Email { get; set; } = string.Empty;
    
    [NotNull, MaxLength(50)]
    public string Password { get; set; } = string.Empty;
    
    [NotNull, MaxLength(50)]
    public string ProfileImage { get; set; } = string.Empty;
    
    [NotNull, MaxLength(300)]
    public string Bio { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public string Role { get; set; } = "User";
    
    public bool IsBlocked { get; set; }
}