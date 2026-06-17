using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoMVC.Data;
using ProyectoMVC.Models;

namespace ProyectoMVC.Controllers;

public class PlayersController : Controller
{
    private readonly ApplicationDbContext _context;

    public PlayersController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var players = await _context.Players.Include(p => p.Team).ToListAsync();
        return View(players);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var player = await _context.Players
            .Include(p => p.Team)
            .FirstOrDefaultAsync(p => p.PlayerId == id);

        if (player == null)
        {
            return NotFound();
        }

        return View(player);
    }

    public async Task<IActionResult> Create()
    {
        ViewData["TeamId"] = new SelectList(await _context.Teams.OrderBy(t => t.Name).ToListAsync(), "TeamId", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Player player)
    {
        if (ModelState.IsValid)
        {
            _context.Add(player);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["TeamId"] = new SelectList(await _context.Teams.OrderBy(t => t.Name).ToListAsync(), "TeamId", "Name", player.TeamId);
        return View(player);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var player = await _context.Players.FindAsync(id);
        if (player == null)
        {
            return NotFound();
        }

        ViewData["TeamId"] = new SelectList(await _context.Teams.OrderBy(t => t.Name).ToListAsync(), "TeamId", "Name", player.TeamId);
        return View(player);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Player player)
    {
        if (id != player.PlayerId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(player);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PlayerExists(player.PlayerId))
                {
                    return NotFound();
                }
                throw;
            }
            return RedirectToAction(nameof(Index));
        }

        ViewData["TeamId"] = new SelectList(await _context.Teams.OrderBy(t => t.Name).ToListAsync(), "TeamId", "Name", player.TeamId);
        return View(player);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var player = await _context.Players
            .Include(p => p.Team)
            .FirstOrDefaultAsync(p => p.PlayerId == id);

        if (player == null)
        {
            return NotFound();
        }

        return View(player);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var player = await _context.Players.FindAsync(id);
        if (player != null)
        {
            _context.Players.Remove(player);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool PlayerExists(int id)
    {
        return _context.Players.Any(e => e.PlayerId == id);
    }
}
