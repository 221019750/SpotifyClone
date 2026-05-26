using Microsoft.AspNetCore.Mvc;
using SpotifyClone.Data;
using SpotifyClone.Models;

namespace SpotifyClone.Controllers
{
    public class SongsController : Controller
    {
        private readonly AppDbContext _context;

        public SongsController(AppDbContext context)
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

        // SONGS PAGE + SEARCH
        public IActionResult Index(string search)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            var songs = _context.Songs.ToList();

            // SEARCH FILTER
            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower();

                songs = songs.Where(s =>
                    s.Title.ToLower().Contains(search) ||
                    s.Artist.ToLower().Contains(search)
                ).ToList();
            }

            ViewBag.Search = search;

            return View(songs);
        }

        // UPLOAD PAGE
        public IActionResult Upload()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            return View();
        }

        // UPLOAD SONG
        [HttpPost]
        public IActionResult Upload(
            string title,
            string artist,
            IFormFile file,
            IFormFile cover
        )
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            if (file == null || file.Length == 0)
            {
                return View();
            }

            // SONG FILE
            var fileName =
                Path.GetFileName(file.FileName);

            var songsFolder =
                Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/songs"
                );

            if (!Directory.Exists(songsFolder))
            {
                Directory.CreateDirectory(songsFolder);
            }

            var songPath =
                Path.Combine(songsFolder, fileName);

            using (var stream =
                new FileStream(songPath, FileMode.Create))
            {
                file.CopyTo(stream);
            }

            // COVER IMAGE
            string coverFileName = "";

            if (cover != null)
            {
                coverFileName =
                    Path.GetFileName(cover.FileName);

                var coversFolder =
                    Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/covers"
                    );

                if (!Directory.Exists(coversFolder))
                {
                    Directory.CreateDirectory(coversFolder);
                }

                var coverPath =
                    Path.Combine(
                        coversFolder,
                        coverFileName
                    );

                using (var stream =
                    new FileStream(coverPath, FileMode.Create))
                {
                    cover.CopyTo(stream);
                }
            }

            // SAVE SONG
            var song = new Song
            {
                Title = title,
                Artist = artist,
                FileName = fileName,
                CoverImage = coverFileName
            };

            _context.Songs.Add(song);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}