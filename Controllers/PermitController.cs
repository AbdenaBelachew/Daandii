using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using QRCoder;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Daandii.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

public class PermitController : Controller
{
    private readonly KiyyooContext _context;

    public PermitController(KiyyooContext context)
    {
        _context = context;
    }

    // GET: /Permit
    public async Task<IActionResult> Index()
    {
        var permits = await _context.Permits
            .Include(p => p.Team)
            .OrderByDescending(p => p.CreatedAt)
            .Take(1000)
            .ToListAsync();

        return View(permits);
    }

    // GET: /Permit/Create
    public IActionResult Create()
    {
        ViewData["TeamId"] = new SelectList(_context.TourTeams, "Id", "Id");
        return View();
    }

    // POST: /Permit/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Permit permit)
    {
        // Set values before validation
        permit.CreatedAt = DateTime.Now;
        permit.Status = "Approved";

        if (ModelState.IsValid)
        {
            string qrText = $"Permit-{permit.TeamId}-{permit.Trail}-{permit.Date:yyyyMMdd}";

            using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrText, QRCodeGenerator.ECCLevel.Q);
                var svgQrCode = new SvgQRCode(qrCodeData);
                string svg = svgQrCode.GetGraphic(5);
                permit.QrCode = "data:image/svg+xml;utf8," + svg;
            }

            _context.Permits.Add(permit);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Optional: Show model errors
        var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
        ViewBag.Errors = errors.ToList();

        ViewData["TeamId"] = new SelectList(_context.TourTeams, "Id", "Id", permit.TeamId);
        return View(permit);
    }
}
