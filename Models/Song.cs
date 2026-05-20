namespace SpotifyClone.Models
{
    public class Song
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Artist { get; set; }

        public string AudioFilePath { get; set; }

        public string CoverImagePath { get; set; }
    }
}