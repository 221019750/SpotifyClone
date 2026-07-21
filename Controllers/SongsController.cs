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

        // INDEX (LIST SONGS)
        public IActionResult Index()
        {
            var songs = _context.Songs.ToList();
            return View(songs);
        }

        // UPLOAD PAGE
        public IActionResult Upload()
        {
            return View();
        }

        // HANDLE UPLOAD
        [HttpPost]
        public IActionResult Upload(string title, string artist, IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                var fileName = Path.GetFileName(file.FileName);

                var folderPath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/songs"
                );

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                var path = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                var song = new Song
                {
                    Title = title,
                    Artist = artist,
                    FileName = fileName
                };

                _context.Songs.Add(song);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}