namespace backend.Models;

public class LpSnapshot {
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;
    
    public string QueueType { get; set; } = string.Empty; // "RANKED_SOLO_5x5", "RANKED_FLEX_SR"
    public string Tier { get; set; } = string.Empty;
    public string Rank { get; set; } = string.Empty;
    public int LeaguePoints { get; set; }
    public DateTimeOffset TakenAt { get; set; }
}
