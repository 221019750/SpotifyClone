using Microsoft.AspNetCore.Mvc;
using SpotifyClone.Data;
using System.Linq;

namespace SpotifyClone.Controllers
{
    public class ArtistsController : Controller
    {
        private readonly AppDbContext _context;

        public ArtistsController(AppDbContext context)
        {
            _context = context;
        }

        // CHECK LOGIN
        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("UserEmail") != null;
        }

        // SHOW ALL ARTISTS
        public IActionResult Index()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var artists = _context.Songs
                .Select(s => s.Artist)
                .Distinct()
                .ToList();

            return View(artists);
        }

        // ARTIST DETAILS PAGE
        public IActionResult Details(string name)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction("Login", "Account");
            }

            var songs = _context.Songs
                .Where(s => s.Artist == name)
                .ToList();

            ViewBag.ArtistName = name;

            return View(songs);
        }
    }
}