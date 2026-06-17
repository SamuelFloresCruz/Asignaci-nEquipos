using System.ComponentModel.DataAnnotations;

namespace ProyectoMVC.Models;

public class Player
{
    public int PlayerId { get; set; }

    [Display(Name = "Nombre")]
    public string FirstName { get; set; } = string.Empty;

    [Display(Name = "Apellido")]
    public string LastName { get; set; } = string.Empty;

    [Display(Name = "Posición")]
    public string? Position { get; set; }

    public int? TeamId { get; set; }
    public Team? Team { get; set; }
}
