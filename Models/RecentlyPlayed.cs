namespace SpotifyClone.Models
{
    public class RecentlyPlayed
    {
        public int Id { get; set; }

        public string UserEmail { get; set; }

        public int SongId { get; set; }

        public DateTime PlayedAt { get; set; }
    }
}