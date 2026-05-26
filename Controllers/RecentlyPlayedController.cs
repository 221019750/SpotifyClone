using Microsoft.AspNetCore.Mvc;
using SpotifyClone.Data;

namespace SpotifyClone.Controllers
{
    public class RecentlyPlayedController : Controller
    {
        private readonly AppDbContext _context;

        public RecentlyPlayedController(
            AppDbContext context
        )
        {
            _context = context;
        }

        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString(
                "UserEmail"
            ) != null;
        }

        public IActionResult Index()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            var userEmail =
                HttpContext.Session.GetString(
                    "UserEmail"
                );

            var recentSongs =
                _context.RecentlyPlayed
                    .Where(r =>
                        r.UserEmail == userEmail
                    )
                    .OrderByDescending(r =>
                        r.PlayedAt
                    )
                    .ToList();

            var songIds =
                recentSongs.Select(r => r.SongId).ToList();

            var songs =
                _context.Songs
                    .Where(s => songIds.Contains(s.Id))
                    .ToList();

            return View(songs);
        }
    }
}