using System.ComponentModel.DataAnnotations;

namespace Fall2025_Project3_cmharland.Models
{
    public class Actor
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Gender { get; set; } = string.Empty;

        [Range(0, 120)]
        public int Age { get; set; }

        public string IMDBLink { get; set; } = string.Empty;

        public byte[]? Photo { get; set; }

        public ICollection<ActorMovie> ActorMovies { get; set; } = new List<ActorMovie>();

    }
}
