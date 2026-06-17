using System.ComponentModel.DataAnnotations;

namespace ProyectoMVC.Models;

public class Team
{
    public int TeamId { get; set; }

    [Display(Name = "Nombre")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Entrenador")]
    public string? Coach { get; set; }

    [Display(Name = "Ciudad")]
    public string? City { get; set; }

    public ICollection<Player> Players { get; set; } = new List<Player>();
}
