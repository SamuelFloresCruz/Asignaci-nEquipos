namespace ProyectoMVC.Models;

public class AssignmentViewModel
{
    public List<Team> Teams { get; set; } = [];
    public Team? SelectedTeam { get; set; }
    public List<Player> AvailablePlayers { get; set; } = [];
}
