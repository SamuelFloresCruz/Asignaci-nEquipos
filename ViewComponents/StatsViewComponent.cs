using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoMVC.Data;

namespace ProyectoMVC.ViewComponents;

public class StatsViewComponent : ViewComponent
{
    private readonly ApplicationDbContext _context;

    public StatsViewComponent(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var playerCount = await _context.Players.CountAsync();
        var teamCount = await _context.Teams.CountAsync();

        return View((playerCount, teamCount));
    }
}
