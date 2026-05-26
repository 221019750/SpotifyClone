using Microsoft.AspNetCore.Mvc;

namespace SpotifyClone.Models
{
    public class Favorite
    {
        public int Id { get; set; }

        public int SongId { get; set; }

        public Song Song { get; set; }
    }
}
