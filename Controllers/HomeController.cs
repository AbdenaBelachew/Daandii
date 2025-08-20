using Daandii.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Daandii.Controllers
{
    
    public class HomeController : Controller
    {


        private readonly KiyyooContext _context;

        public HomeController(KiyyooContext context)
        {
            _context = context;
        }
        // public IActionResult Index()
        // {
        //     // Check if user is logged in
        //     if (HttpContext.Session.GetString("UserRole") == null)
        //     {
        //         return RedirectToAction("Login", "Users");
        //     }
        //     return View();
        // }

        public IActionResult Index()
        {
            var tours = _context.Tours
                .Include(t => t.Guide)
                .Where(t => t.Date >= DateTime.Today)
                .ToList();
            return View(tours);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Error404()
        {
            return View();
        }

        public IActionResult Blank()
        {
            return View();
        }
    }
}