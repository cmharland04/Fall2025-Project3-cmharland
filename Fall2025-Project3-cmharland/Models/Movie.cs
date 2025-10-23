using System.ComponentModel.DataAnnotations;

namespace Fall2025_Project3_cmharland.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string IMDBLink { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Genre { get; set; } = string.Empty;

        [Range(1888, 2100)]
        public int ReleaseYear { get; set; }

        public byte[]? Poster { get; set; }

        public ICollection<ActorMovie> ActorMovies { get; set; } = new List<ActorMovie>();
    }
}
