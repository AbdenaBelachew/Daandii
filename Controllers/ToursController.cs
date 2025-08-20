using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Daandii.Models;
using System.Text;
using System.Web;
using SelectPdf;

namespace Daandii.Controllers
{
    public class ToursController : Controller
    {
        private readonly KiyyooContext _context;

        public ToursController(KiyyooContext context)
        {
            _context = context;
        }

        // List available tours
        public IActionResult Index()
        {
            var tours = _context.Tours
                .Include(t => t.Guide)
                .Where(t => t.Date != null)
                .ToList();
            return View(tours);
        }

        [HttpGet]
        public IActionResult Register(int id)
        {
            var tour = _context.Tours.Find(id);
            if (tour == null) return NotFound();
            ViewData["TourTitle"] = tour.Title;
            return View(new TourRegistration { TourId = id });
        }

        // [HttpPost]
        // [ValidateAntiForgeryToken]
        // public IActionResult Register(TourRegistration registration)
        // {
        //     if (ModelState.IsValid)
        //     {
        //         registration.Id = 0; // Ensure Id is not set (let SQL Server auto-increment)
        //         registration.RegistrationDate = DateTime.Now;
        //         _context.TourRegistrations.Add(registration);
        //         _context.SaveChanges();
        //         return RedirectToAction(nameof(Index));
        //     }
        //     ViewData["TourTitle"] = _context.Tours.Find(registration.TourId)?.Title;
        //     return View(registration);
        // }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(TourRegistration registration)
        {
            if (ModelState.IsValid)
            {
                registration.RegistrationDate = DateTime.Now;
                _context.TourRegistrations.Add(registration);
                _context.SaveChanges();
                return Ok(); // <- for AJAX
            }

            return BadRequest(ModelState); // optional
        }


        [HttpGet]
        public IActionResult RegisteredHikers(int id)
        {
            var tour = _context.Tours
                .Include(t => t.Guide)
                .Include(t => t.TourRegistrations)
                .FirstOrDefault(t => t.Id == id);
            if (tour == null) return NotFound();
            ViewData["TourTitle"] = tour.Title;
            return View(tour);
        }

          [HttpGet]
        public IActionResult ExportHikersToPdf(int id)
        {
            var tour = _context.Tours
                .Include(t => t.Guide)
                .Include(t => t.TourRegistrations)
                .FirstOrDefault(t => t.Id == id);
            if (tour == null) return NotFound();

            // Generate HTML content for PDF
            var htmlContent = new StringBuilder();
            htmlContent.AppendLine(@"<!DOCTYPE html>");
            htmlContent.AppendLine(@"<html>");
            htmlContent.AppendLine(@"<head>");
            htmlContent.AppendLine(@"<style>");
            htmlContent.AppendLine(@"body { font-family: Arial, sans-serif; margin: 40px; color: #2c3e50; }");
            htmlContent.AppendLine(@"h1 { text-align: center; color: #28a745; font-size: 24pt; margin-bottom: 20px; }");
            htmlContent.AppendLine(@"h2 { color: #28a745; font-size: 18pt; margin-top: 20px; }");
            htmlContent.AppendLine(@"table { width: 100%; border-collapse: collapse; margin-top: 20px; }");
            htmlContent.AppendLine(@"th, td { border: 1px solid #ddd; padding: 12px; text-align: left; font-size: 12pt; }");
            htmlContent.AppendLine(@"th { background-color: #28a745; color: white; }");
            htmlContent.AppendLine(@"p { margin: 8px 0; font-size: 12pt; }");
            htmlContent.AppendLine(@".header { text-align: center; font-size: 10pt; color: #666; margin-bottom: 20px; }");
            htmlContent.AppendLine(@"</style>");
            htmlContent.AppendLine(@"</head>");
            htmlContent.AppendLine(@"<body>");
            htmlContent.AppendLine(@"<div class='header'>HikeSafe Platform - Registered Hikers</div>");
            htmlContent.AppendLine($@"<h1>Registered Hikers for {HttpUtility.HtmlEncode(tour.Title)}</h1>");
            htmlContent.AppendLine(@"<h2>Tour Details</h2>");
            htmlContent.AppendLine($@"<p><strong>Tour Name:</strong> {HttpUtility.HtmlEncode(tour.Title)}</p>");
            htmlContent.AppendLine($@"<p><strong>Date:</strong> {tour.Date}</p>");
            htmlContent.AppendLine($@"<p><strong>Location:</strong> {HttpUtility.HtmlEncode(tour.Location ?? "N/A")}</p>");
            htmlContent.AppendLine($@"<p><strong>Duration:</strong> {HttpUtility.HtmlEncode(tour.Duration ?? "N/A")}</p>");
            htmlContent.AppendLine(@"<h2>Guide Details</h2>");
            htmlContent.AppendLine($@"<p><strong>Name:</strong> {HttpUtility.HtmlEncode(tour.Guide.Name)}</p>");
            htmlContent.AppendLine($@"<p><strong>Contact:</strong> {HttpUtility.HtmlEncode(tour.Guide.Contact ?? "N/A")}</p>");
            htmlContent.AppendLine(@"<h2>Registered Hikers</h2>");
            if (tour.TourRegistrations.Any())
            {
                htmlContent.AppendLine(@"<table>");
                htmlContent.AppendLine(@"<tr><th>Name</th><th>Email</th><th>Registration Date</th></tr>");
                foreach (var hiker in tour.TourRegistrations)
                {
                    htmlContent.AppendLine($@"<tr><td>{HttpUtility.HtmlEncode(hiker.UserName)}</td><td>{HttpUtility.HtmlEncode(hiker.Contacts)}</td><td>{hiker.RegistrationDate}</td></tr>");
                }
                htmlContent.AppendLine(@"</table>");
            }
            else
            {
                htmlContent.AppendLine(@"<p>No hikers registered for this tour.</p>");
            }
            htmlContent.AppendLine(@"</body>");
            htmlContent.AppendLine(@"</html>");

            // Convert HTML to PDF
          var converter = new HtmlToPdf();
        converter.Options.PdfPageSize = PdfPageSize.A4;
        converter.Options.PdfPageOrientation = PdfPageOrientation.Portrait;
        converter.Options.MarginLeft = 20;
        converter.Options.MarginRight = 20;
        converter.Options.MarginTop = 20;
        converter.Options.MarginBottom = 80; // Increased to accommodate larger stamp

        converter.Options.DisplayFooter = true;
        converter.Footer.Height = 200; // Increased to accommodate larger stamp
        string imagePath = @"D:\Projects\Daandii\wwwroot\img\Stamping.png";
        float stampWidth = 300; // Increased from 40 to 80
        float xPosition = (595 - stampWidth) / 2; // Center the larger image
        var imageSection = new PdfImageSection(xPosition, 20, stampWidth, imagePath); // x, y, width, path
        converter.Footer.Add(imageSection);

            var pdf = converter.ConvertHtmlString(htmlContent.ToString());
            var pdfBytes = pdf.Save();
            pdf.Close();

            return File(pdfBytes, "application/pdf", $"Hikers_{tour.Title}.pdf");
        }
    }
}