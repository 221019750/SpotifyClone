using System.Linq;
using Microsoft.AspNetCore.Mvc;
using SpotifyClone.Data;
using SpotifyClone.Models;

namespace SpotifyClone.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // REGISTER PAGE
        public IActionResult Register()
        {
            return View();
        }

        // REGISTER USER
        [HttpPost]
        public IActionResult Register(User user)
        {
            _context.Users.Add(user);

            _context.SaveChanges();

            HttpContext.Session.SetString(
                "UserEmail",
                user.Email
            );

            return RedirectToAction(
                "Index",
                "Home"
            );
        }

        // LOGIN PAGE
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN USER
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _context.Users
                .FirstOrDefault(u =>
                    u.Email == email &&
                    u.Password == password
                );

            if (user != null)
            {
                HttpContext.Session.SetString(
                    "UserEmail",
                    user.Email
                );

                return RedirectToAction(
                    "Index",
                    "Home"
                );
            }

            ViewBag.Message =
                "Invalid email or password";

            return View();
        }

        // LOGOUT USER
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            // GO TO LANDING PAGE
            return RedirectToAction(
                "Index",
                "Home"
            );
        }
    }
}