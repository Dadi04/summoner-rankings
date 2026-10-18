namespace backend.Models;

public class ChampionStats {
    public long Id { get; set; }
    
    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;
    
    public int ChampionId { get; set; }
    public int QueueId { get; set; } // 0 - all mods, 420 - solo/duo, 440 - flex
    
    public int Games { get; set; }
    public int Wins { get; set; }
    public int Kills { get; set; }
    public int Deaths { get; set; }
    public int Assists { get; set; }
    
    public long Cs { get; set; }
    public long DamageDealt { get; set; }
    public long GoldEarned { get; set; }
    public long TimePlayedSeconds { get; set; }
}