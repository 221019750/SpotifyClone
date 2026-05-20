using Microsoft.EntityFrameworkCore;
using SpotifyClone.Models;

namespace SpotifyClone.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Song> Songs { get; set; }

        public DbSet<User> Users { get; set; }
    }
}