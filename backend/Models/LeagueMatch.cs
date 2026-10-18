namespace backend.Models;

public class LeagueMatch {
    public int Id {get; set;}
    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;
    
    public string MatchId { get; set; } = string.Empty;
    public int QueueId { get; set; } // 420 - solo/duo, 440 - flex ...
    public int ChampionId { get; set; }
    public string Role { get; set; } = string.Empty; // "TOP", "JUNGLE", "MIDDLE", "BOTTOM", "UTILITY"
    public bool Win { get; set; }
    public long MatchEndTimestamp { get; set; }
    
    public string MatchJson { get; set; } = null!; // ?
}