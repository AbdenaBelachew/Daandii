using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Daandii.Models;
using SelectPdf;
using System.Web;
using System.Text;

namespace Daandii.Controllers
{
    public class GuidesController : Controller
    {
        private readonly KiyyooContext _context;

        public GuidesController(KiyyooContext context)
        {
            _context = context;
        }

        // GET: Guides
        public async Task<IActionResult> Index()
        {
            var guides = await _context.Guides.Take(1000).ToListAsync();
            return View(guides);
        }

            public async Task<IActionResult> Manage()
        {
            var guides = await _context.Guides.Where(a=>a.Status == "pending").Take(1000).ToListAsync();
            // var pending = _context.Guides.Where(a => a.Status
            //  == "pending").ToList();
            return View(guides);
        }

     [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int Gid, string action)
    {
        if (action != "approve")
        {
            return BadRequest(new { success = false, message = "Invalid action." });
        }

        var guide = await _context.Guides.FindAsync(Gid);
        if (guide == null)
        {
            return NotFound(new { success = false, message = "Guide not found." });
        }

        if (guide.Status != "Approved")
        {
            guide.Status = "Approved";
            _context.Entry(guide).Property(u => u.Status).IsModified = true;
            await _context.SaveChangesAsync();
        }

        return Json(new { success = true });
    }

        // GET: Guides/Details/5
       public IActionResult Detail(int id)
        {
            var guide = _context.Guides.Find(id);
            if (guide == null)
            {
                return NotFound();
            }
            return View(guide);
        }

        // // GET: Guides/Create
        // public IActionResult Create()
        // {
        //     return View();
        // }

        // // POST: Guides/Create
        // [HttpPost]
        // [ValidateAntiForgeryToken]
        // public IActionResult Create(Guide guide)
        // {
        //     if (ModelState.IsValid)
        //     {

        //         _context.Guides.Add(guide);
        //                 _context.SaveChanges();
        //                 return RedirectToAction(nameof(Index));

        //     }
        //     return View(guide);
        // }



        // GET: Guides/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Guides/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Guide guide, IFormFile certificationFile)
        {
            try
            {
                // Log incoming data for debugging
            
                // Check if file is provided
                if (certificationFile == null || certificationFile.Length == 0)
                {
                    ModelState.AddModelError("certificationFile", "Please upload a certification file.");
                    
                }
                else
                {
                    // Validate file type
                    var allowedExtensions = new[] { ".pdf", ".png", ".jpg", ".jpeg" };
                    var extension = Path.GetExtension(certificationFile.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("certificationFile", "Only PDF, PNG, or JPG files are allowed.");
          
                    }
                }
                // Handle file upload
                if (certificationFile != null && certificationFile.Length > 0)
                {
                    try
                    {
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                        Directory.CreateDirectory(uploadsFolder); // Ensure directory exists

                        var fileName = $"{guide.Name}_{Path.GetFileNameWithoutExtension(certificationFile.FileName)}_{Guid.NewGuid()}{Path.GetExtension(certificationFile.FileName)}";
                        var filePath = Path.Combine(uploadsFolder, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await certificationFile.CopyToAsync(stream);
                        }

                        guide.Certification = $"/uploads/{fileName}";
             
                    }
                    catch (Exception ex)
                    {
                        ModelState.AddModelError("", "Error saving file: " + ex.Message);
                  
                        return View(guide);
                    }
                }

                // Save guide to database
                guide.Status = "Pending";
                _context.Guides.Add(guide);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Guide created successfully!";

                return RedirectToAction(nameof(Create));
            }
            catch (Exception ex)
            {
          
                ModelState.AddModelError("", "An error occurred while saving the guide. Please try again.");
                return View(guide);
            }
        }



        // GET: Guides/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var guide = await _context.Guides.FindAsync(id);
            if (guide == null) return NotFound();

            return View(guide);
        }

        // POST: Guides/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Certification,Contact,Status,Created_At")] Guide guide)
        {
            if (id != guide.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(guide);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GuideExists(guide.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(guide);
        }

        // GET: Guides/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var guide = await _context.Guides.FirstOrDefaultAsync(m => m.Id == id);
            if (guide == null) return NotFound();

            return View(guide);
        }

        // POST: Guides/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var guide = await _context.Guides.FindAsync(id);
            if (guide != null)
            {
                _context.Guides.Remove(guide);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        
        [HttpGet]
        public IActionResult CreateTour(int guideId)
        {
            var guide = _context.Guides.Find(guideId);
            if (guide == null || guide.Status != "Approved") return NotFound();
            ViewData["GuideId"] = guideId;
            ViewData["GuideName"] = guide.Name;
            return View(); // Looks for /Views/Guides/CreateTour.cshtml
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateTour(Tour tour)
        {
            if (ModelState.IsValid)
            {
                _context.Tours.Add(tour);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index), new { id = tour.GuideId }); // Fixed from "Detail" to "Details"
            }
            ViewData["GuideId"] = tour.GuideId;
            ViewData["GuideName"] = _context.Guides.Find(tour.GuideId)?.Name;
            return View(tour);
        }

        //     [HttpGet]
        // public async Task<IActionResult> GenerateCertificate(int Gid)
        // {
        //     // Fetch the guide from the database
        //     var guide = await _context.Guides.FindAsync(Gid);
        //     if (guide == null || guide.Status != "Approved")
        //     {
        //         return NotFound();
        //     }

        //     // Generate HTML content for PDF
        //     var htmlContent = new StringBuilder();
        //     htmlContent.AppendLine(@"<!DOCTYPE html>");
        //     htmlContent.AppendLine(@"<html>");
        //     htmlContent.AppendLine(@"<head>");
        //     htmlContent.AppendLine(@"<style>");
        //     htmlContent.AppendLine(@"body { font-family: Arial, sans-serif; margin: 40px; color: #2c3e50; }");
        //     htmlContent.AppendLine(@"h1 { text-align: center; color: #28a745; font-size: 24pt; margin-bottom: 20px; }");
        //     htmlContent.AppendLine(@"h2 { color: #28a745; font-size: 18pt; margin-top: 20px; }");
        //     htmlContent.AppendLine(@"p { margin: 8px 0; font-size: 12pt; }");
        //     htmlContent.AppendLine(@".header { text-align: center; font-size: 10pt; color: #666; margin-bottom: 20px; }");
        //     htmlContent.AppendLine(@".certificate-border { border: 2px solid #28a745; padding: 20px; border-radius: 10px; }");
        //     htmlContent.AppendLine(@"</style>");
        //     htmlContent.AppendLine(@"</head>");
        //     htmlContent.AppendLine(@"<body>");
        //     htmlContent.AppendLine(@"<div class='header'>HikeSafe Platform - Official Guide Certificate</div>");
        //     htmlContent.AppendLine(@"<div class='certificate-border'>");
        //     htmlContent.AppendLine($@"<h1>Certificate of Approval</h1>");
        //     htmlContent.AppendLine($@"<p style='text-align: center; font-size: 14pt;'>This certifies that</p>");
        //     htmlContent.AppendLine($@"<h2 style='text-align: center;'>{HttpUtility.HtmlEncode(guide.Name)}</h2>");
        //     htmlContent.AppendLine($@"<p style='text-align: center; font-size: 12pt;'>has been approved as a Guide for HikeSafe Platform</p>");
        //     htmlContent.AppendLine(@"<h2>Guide Details</h2>");
        //     htmlContent.AppendLine($@"<p><strong>Name:</strong> {HttpUtility.HtmlEncode(guide.Name)}</p>");
        //     htmlContent.AppendLine($@"<p><strong>Certification:</strong> {HttpUtility.HtmlEncode(guide.Certification ?? "N/A")}</p>");
        //     htmlContent.AppendLine($@"<p><strong>Contact:</strong> {HttpUtility.HtmlEncode(guide.Contact ?? "N/A")}</p>");
        //     htmlContent.AppendLine($@"<p><strong>Issue Date:</strong> {DateTime.Now:MMMM dd, yyyy}</p>");
        //     htmlContent.AppendLine($@"<p><strong>Status:</strong> {HttpUtility.HtmlEncode(guide.Status)}</p>");
        //     htmlContent.AppendLine(@"</div>");
        //     htmlContent.AppendLine(@"</body>");
        //     htmlContent.AppendLine(@"</html>");

        //     // Convert HTML to PDF

        //     var converter = new HtmlToPdf();
        //     converter.Options.PdfPageSize = PdfPageSize.A4;
        //     converter.Options.PdfPageOrientation = PdfPageOrientation.Portrait;
        //     converter.Options.MarginLeft = 20;
        //     converter.Options.MarginRight = 20;
        //     converter.Options.MarginTop = 20;
        //     converter.Options.MarginBottom = 80; // Increased to accommodate larger stamp

        //     converter.Options.DisplayFooter = true;
        //     converter.Footer.Height = 300; // Increased to accommodate larger stamp
        //     string imagePath = @"D:\Projects\Daandii\wwwroot\img\Stamping.png";
        //     float stampWidth = 400; // Increased from 40 to 80
        //     float xPosition = (595 - stampWidth) / 2; // Center the larger image
        //     var imageSection = new PdfImageSection(xPosition, 20, stampWidth, imagePath); // x, y, width, path
        //     converter.Footer.Add(imageSection);

        //     var pdf = converter.ConvertHtmlString(htmlContent.ToString());
        //     var pdfBytes = pdf.Save();
        //     pdf.Close();

        //     return File(pdfBytes, "application/pdf", $"Certificate_{guide.Name}.pdf");
        // }

[HttpGet]
    public async Task<IActionResult> GenerateCertificate(int Gid)
    {
        var guide = await _context.Guides.FindAsync(Gid);
        if (guide == null || guide.Status != "Approved")
        {
            return NotFound();
        }

        var issueDate = DateTime.Now;
        var expirationDate = issueDate.AddYears(1);

        var htmlContent = new StringBuilder();
        htmlContent.AppendLine(@"<!DOCTYPE html>");
        htmlContent.AppendLine(@"<html>");
        htmlContent.AppendLine(@"<head>");
        htmlContent.AppendLine(@"<style>");
        htmlContent.AppendLine(@"body { font-family: Arial, sans-serif; margin: 40px; color: #2c3e50; }");
        htmlContent.AppendLine(@"p.header { text-align: center; font-size: 12pt; color: #666; font-weight: bold; margin-bottom: 20px; }");
        htmlContent.AppendLine(@"div.certificate-border { border: 2px solid #28a745; padding: 20px; border-radius: 10px; max-width: 600px; margin: 0 auto; }");
        htmlContent.AppendLine(@"p.certificate-text { text-align: center; font-size: 11pt; line-height: 1.6; margin: 25px 20px; max-width: 600px; margin-left: auto; margin-right: auto; }");
        htmlContent.AppendLine(@"</style>");
        htmlContent.AppendLine(@"</head>");
        htmlContent.AppendLine(@"<body>");
        htmlContent.AppendLine(@"<p class='header'>HikeSafe Platform - Official Guide Certificate</p>");
        htmlContent.AppendLine(@"<div class='certificate-border'>");
        htmlContent.AppendLine($@"<p class='certificate-text'>On this day, the HikeSafe Platform proudly certifies that {HttpUtility.HtmlEncode(guide.Name)} has achieved the esteemed designation of an Approved Guide, having demonstrated exceptional qualifications and unwavering commitment to the highest standards of guidance. 
        With contact information {HttpUtility.HtmlEncode(guide.Contact ?? "N/A")}, and an exemplary status of {HttpUtility.HtmlEncode(guide.Status)}, this certificate is conferred on {issueDate:MMMM dd, yyyy} and shall remain valid until {expirationDate:MMMM dd, yyyy}, symbolizing their dedication to excellence in guiding within the HikeSafe community.</p>");
        htmlContent.AppendLine(@"</div>");
        htmlContent.AppendLine(@"</body>");
        htmlContent.AppendLine(@"</html>");

        var converter = new HtmlToPdf();
        converter.Options.PdfPageSize = PdfPageSize.A4;
        converter.Options.PdfPageOrientation = PdfPageOrientation.Landscape; // Changed to Landscape
        converter.Options.MarginLeft = 40;
        converter.Options.MarginRight = 40;
        converter.Options.MarginTop = 60; // Increased for vertical centering
        converter.Options.MarginBottom = 100; // Increased to accommodate stamp

        converter.Options.DisplayFooter = true;
        converter.Footer.Height = 160;
        string imagePath = @"D:\Projects\Daandii\wwwroot\img\stamping.png";
        float stampWidth = 380;
        float xPosition = (842 - stampWidth) / 2; // Center on landscape A4 (842 points wide)
        var imageSection = new PdfImageSection(xPosition, 20, stampWidth, imagePath);
        converter.Footer.Add(imageSection);

        var pdf = converter.ConvertHtmlString(htmlContent.ToString());
        var pdfBytes = pdf.Save();
        pdf.Close();

        return File(pdfBytes, "application/pdf", $"Certificate_{guide.Name}.pdf");
    }
        private bool GuideExists(int id)
        {
            return _context.Guides.Any(e => e.Id == id);
        }
    }
}
