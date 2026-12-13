using Mergance.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Mergance.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Show Login Page
        public IActionResult Login()
        {
            return View();
        }

        // Login User
        [HttpPost]
        public async Task<IActionResult> Login(
            string username,
            string password)
        {
            var user = await _context.AppUsers
                .FirstOrDefaultAsync(u =>
                    u.Username == username);

            if (user == null ||
                user.PasswordHash != password)
            {
                ViewBag.Error =
                    "Invalid username or password.";

                return View();
            }

            HttpContext.Session.SetInt32(
                "UserId",
                user.Id);

            HttpContext.Session.SetString(
                "Username",
                user.Username);

            return RedirectToAction(
                "Index",
                "Company");
        }

        // Show Register Page
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost] public async Task<IActionResult> Register(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)) 
            { 
                ViewBag.Error = "Username and password are required."; 
                return View();
            }
            bool userExists = await _context.AppUsers.AnyAsync(u => u.Username == username); 
            if (userExists)
            { 
                ViewBag.Error = "Username already exists."; return View();
            }
            var user = new Models.AppUser { Username = username, PasswordHash = password }; 
            _context.AppUsers.Add(user); 
            await _context.SaveChangesAsync(); 
            return RedirectToAction("Login"); }

        // Logout User
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }

}
