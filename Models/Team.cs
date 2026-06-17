namespace ProyectoMVC.Models;

public class Team
{
    public int TeamId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Coach { get; set; }
    public string? City { get; set; }

    public ICollection<Player> Players { get; set; } = new List<Player>();
}
