using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoMVC.Data;
using ProyectoMVC.Models;

namespace ProyectoMVC.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? teamId)
    {
        var teams = await _context.Teams
            .Include(t => t.Players)
            .OrderBy(t => t.Name)
            .ToListAsync();

        var selectedTeam = teamId.HasValue
            ? teams.FirstOrDefault(t => t.TeamId == teamId.Value)
            : teams.FirstOrDefault();

        var availablePlayers = await _context.Players
            .Where(p => p.TeamId == null)
            .OrderBy(p => p.LastName)
            .ToListAsync();

        var model = new AssignmentViewModel
        {
            Teams = teams,
            SelectedTeam = selectedTeam,
            AvailablePlayers = availablePlayers
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignPlayer(int playerId, int teamId)
    {
        var player = await _context.Players.FindAsync(playerId);
        if (player != null)
        {
            player.TeamId = teamId;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index), new { teamId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemovePlayer(int playerId, int teamId)
    {
        var player = await _context.Players.FindAsync(playerId);
        if (player != null)
        {
            player.TeamId = null;
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index), new { teamId });
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
