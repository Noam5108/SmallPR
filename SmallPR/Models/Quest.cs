using SQLite;
namespace SmallPR.Models;

[Table("Quests")]
public class Quest
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int AdventureId { get; set; }

    [NotNull, MaxLength(100)]
    public string Location { get; set; } = string.Empty;

    public int EstimatedMinutes { get; set; }

    [NotNull, MaxLength(300)]
    public string Description { get; set; } = string.Empty;

    public double EstimatedCost { get; set; }

    public DateTime? CompletedAt { get; set; }

    public int OrderIndex { get; set; }

    public bool IsCompleted { get; set; }
}