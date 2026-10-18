namespace backend.Models;

public class Player {
    public int Id { get; set; }
    public string Puuid { get; set; } = string.Empty;
    public string GameName { get; set; } = string.Empty;
    public string TagLine { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    
    public int ProfileIconId { get; set; }
    public int SummonerLevel { get; set; }
    public int TotalMasterScore { get; set; }
    
    public string? RankedSoloTier { get; set; }
    public string? RankedSoloRank { get; set; }
    public int RankedSoloLp { get; set; }
    public int RankedSoloWins { get; set; }
    public int RankedSoloLosses { get; set; }
    
    public string? RankedFlexTier { get; set; }
    public string? RankedFlexRank { get; set; }
    public int RankedFlexLp { get; set; }
    public int RankedFlexWins { get; set; }
    public int RankedFlexLosses { get; set; }
    
    public DateTimeOffset LastUpdated { get; set; }
    public long LatestMatchEndTimestamp { get; set; }

    public ICollection<ChampionStats> ChampionStats { get; set; } = new List<ChampionStats>();
    public ICollection<LeagueMatch> LeagueMatches { get; set; } = new List<LeagueMatch>();
    public ICollection<LpSnapshot> LpSnapshots { get; set; } = new List<LpSnapshot>();
    public ICollection<RacePlayer> RacePlayers { get; set; } = new List<RacePlayer>();
    public ICollection<Favorite> FavoritedBy { get; set; } = new List<Favorite>();
}
