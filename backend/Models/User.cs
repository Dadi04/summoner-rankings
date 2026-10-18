namespace backend.Models;

public class User {
    public int Id { get; set; } 
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsAdmin { get; set; } = false;
    public DateTimeOffset CreatedAt { get; set; }
    
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<Race> Races { get; set; } = new List<Race>();
}