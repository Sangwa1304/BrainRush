using SQLite;

namespace BrainRush.Models;

[Table("GameScores")]
public sealed class GameScore
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Mode { get; set; } = "";
    public int Points { get; set; }
    public int CorrectAnswers { get; set; }
    public int TotalQuestions { get; set; }
    public DateTime PlayedAt { get; set; } = DateTime.Now;
}