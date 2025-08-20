using Daandii.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;

namespace Daandii.Controllers
{
    public class UsersController : Controller
    {
        private readonly KiyyooContext _context;

        public UsersController(KiyyooContext context)
        {
            _context = context;
        }

        // GET: Users/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Users/Login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                ViewBag.ErrorMessage = "User not found.";
                return View();
            }

            // Simple password check (for hackathon; use proper hashing in production)
            string hashedPassword = ComputeSha256Hash(password);
            if (user.Password != hashedPassword)
            {
                ViewBag.ErrorMessage = "Invalid password.";
                return View();
            }

            // Store user role and ID in session
            HttpContext.Session.SetString("UserRole", user.Role);
            HttpContext.Session.SetString("UserId", user.UserId.ToString());

            return RedirectToAction("Index", "Home");
        }

        // GET: Users/Create
        // [HttpGet]
        // public IActionResult Create()
        // {
        //     return View();
        // }

        // // POST: Users/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string email, string name, string role, string contact, string password)
        {
            var user = new User
            {

                Email = email,
                Name = name,
                Role = role,
                Contact = contact,
                Password = ComputeSha256Hash(password),
                CreatedAt = DateTime.Now,
                Status = "Pending"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return RedirectToAction("userlist");
        }

       
        private string ComputeSha256Hash(string rawData)
        {
            using SHA256 sha256Hash = SHA256.Create();
            byte[] bytes = sha256Hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(rawData));
            System.Text.StringBuilder builder = new System.Text.StringBuilder();
            for (int i = 0; i < bytes.Length; i++)
            {
                builder.Append(bytes[i].ToString("x2"));
            }
            return builder.ToString();
        }

        public IActionResult userlist()
        {
            var userlists = _context.Users.ToList();
            return View(userlists);
        }

        [HttpPost]
        public IActionResult Approve(int id)
        {
            var users = _context.Users.Find(id);
            if (users != null)
            {
                users.Status = "Approved";
                _context.SaveChanges();
            }
                return RedirectToAction("userlist");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
                return RedirectToAction("userlist");
        }

     
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserRole");
            HttpContext.Session.Remove("UserId");

            // Optional: Clear all session data
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Users");
        }
    }
}