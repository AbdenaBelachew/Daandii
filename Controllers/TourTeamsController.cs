using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Daandii.Models;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;


public class TourTeamsController : Controller
{
    private readonly KiyyooContext _context;

    public TourTeamsController(KiyyooContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var tourTeams = _context.TourTeams.Include(tt => tt.Guide);
        return View(await tourTeams.ToListAsync());
    }

    public IActionResult Create()
    {
        ViewData["GuideId"] = new SelectList(_context.Guides, "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TourTeam tourTeam)
    {
        if (ModelState.IsValid)
        {
            tourTeam.CreatedAt = DateTime.Now;
            _context.Add(tourTeam);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        ViewData["GuideId"] = new SelectList(_context.Guides, "Id", "Name", tourTeam.GuideId);
        return View(tourTeam);
    }
}
