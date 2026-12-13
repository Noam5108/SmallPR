using SQLite;
namespace SmallPR.Models;

[Table("SavedAdventures")]
public class SavedAdventure
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int AdventureId { get; set; }

    public DateTime SavedAt { get; set; } = DateTime.Now;
}