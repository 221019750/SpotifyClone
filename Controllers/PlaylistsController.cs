using Microsoft.AspNetCore.Mvc;
using SpotifyClone.Data;
using SpotifyClone.Models;

namespace SpotifyClone.Controllers
{
    public class PlaylistsController : Controller
    {
        private readonly AppDbContext _context;

        public PlaylistsController(AppDbContext context)
        {
            _context = context;
        }

        // CHECK LOGIN
        private bool IsLoggedIn()
        {
            return HttpContext.Session.GetString("UserEmail") != null;
        }

        // PLAYLIST PAGE
        public IActionResult Index()
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            var playlists = _context.Playlists.ToList();

            return View(playlists);
        }

        // CREATE PLAYLIST
        public IActionResult Create()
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

        [HttpPost]
        public IActionResult Create(Playlist playlist)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            _context.Playlists.Add(playlist);

            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        // PLAYLIST DETAILS
        public IActionResult Details(int id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            var playlist =
                _context.Playlists.FirstOrDefault(
                    p => p.Id == id
                );

            var playlistSongs =
                _context.PlaylistSongs
                    .Where(ps => ps.PlaylistId == id)
                    .ToList();

            var songIds =
                playlistSongs.Select(ps => ps.SongId).ToList();

            var songs =
                _context.Songs
                    .Where(s => songIds.Contains(s.Id))
                    .ToList();

            ViewBag.Playlist = playlist;

            ViewBag.PlaylistSongs = playlistSongs;

            return View(songs);
        }

        // ADD SONG PAGE
        public IActionResult AddSong(int id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            ViewBag.PlaylistId = id;

            var songs = _context.Songs.ToList();

            return View(songs);
        }

        // SAVE SONG TO PLAYLIST
        public IActionResult SaveSong(int playlistId, int songId)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            var playlistSong = new PlaylistSong
            {
                PlaylistId = playlistId,
                SongId = songId
            };

            _context.PlaylistSongs.Add(playlistSong);

            _context.SaveChanges();

            return RedirectToAction(
                "Details",
                new { id = playlistId }
            );
        }

        // REMOVE SONG
        public IActionResult RemoveSong(int id)
        {
            if (!IsLoggedIn())
            {
                return RedirectToAction(
                    "Login",
                    "Account"
                );
            }

            var playlistSong =
                _context.PlaylistSongs
                    .FirstOrDefault(ps => ps.Id == id);

            if (playlistSong != null)
            {
                int playlistId =
                    playlistSong.PlaylistId;

                _context.PlaylistSongs.Remove(playlistSong);

                _context.SaveChanges();

                return RedirectToAction(
                    "Details",
                    new { id = playlistId }
                );
            }

            return RedirectToAction("Index");
        }
    }
}