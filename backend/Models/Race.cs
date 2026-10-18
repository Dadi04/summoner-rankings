namespace backend.Models;

public class Race {
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    public string Title { get; set; } = string.Empty;
    public int Status { get; set; } // 0 = Upcoming, 1 = Active, 2 = Finished
    public bool IsPublic { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? EndingOn { get; set; }
    
    public ICollection<RacePlayer> RacePlayers { get; set; } = new List<RacePlayer>();
}