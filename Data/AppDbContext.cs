using Microsoft.EntityFrameworkCore;
using SpotifyClone.Models;

namespace SpotifyClone.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options
        ) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Song> Songs { get; set; }

        public DbSet<Playlist> Playlists { get; set; }

        public DbSet<PlaylistSong> PlaylistSongs { get; set; }

        public DbSet<Favorite> Favorites { get; set; }

        public DbSet<RecentlyPlayed> RecentlyPlayed { get; set; }
    }
}