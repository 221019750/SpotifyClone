using Microsoft.AspNetCore.Mvc;
using SpotifyClone.Data;
using SpotifyClone.Models;

namespace SpotifyClone.Controllers
{
    public class FavoritesController : Controller
    {
        private readonly AppDbContext _context;

        public FavoritesController(AppDbContext context)
        {
            _context = context;
        }

        // CHECK LOGIN
        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString(
                "UserEmail"
            ) != null;
        }

        // SHOW FAVORITES
        public IActionResult Index()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            var favoriteSongIds =
                _context.Favorites
                    .Select(f => f.SongId)
                    .ToList();

            var songs =
                _context.Songs
                    .Where(s =>
                        favoriteSongIds.Contains(s.Id)
                    )
                    .ToList();

            return View(songs);
        }

        // ADD TO FAVORITES
        public IActionResult Add(int id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            bool alreadyExists =
                _context.Favorites
                    .Any(f => f.SongId == id);

            if (!alreadyExists)
            {
                var favorite = new Favorite
                {
                    SongId = id
                };

                _context.Favorites.Add(favorite);

                _context.SaveChanges();
            }

            return RedirectToAction(
                "Index",
                "Songs"
            );
        }

        // REMOVE FAVORITE
        public IActionResult Remove(int id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            var favorite =
                _context.Favorites
                    .FirstOrDefault(f =>
                        f.SongId == id
                    );

            if (favorite != null)
            {
                _context.Favorites.Remove(favorite);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}