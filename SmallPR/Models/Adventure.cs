using SQLite;
namespace SmallPR.Models;
[Table("Adventures")]
public class Adventure
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(50)]
    public string Title { get; set; } = string.Empty;

    [NotNull, MaxLength(300)]
    public string Description { get; set; } = string.Empty;

    [NotNull, MaxLength(25)]
    public string Category { get; set; } = string.Empty;

    [NotNull, MaxLength(30)]
    public string Difficulty { get; set; } = "Easy";

    public int CreatedByUserId { get; set; }
    
    public bool IsCompleted { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}