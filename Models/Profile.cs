using System.ComponentModel.DataAnnotations;

namespace DatingApp.Models
{
    public class Profile
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = "";

        public string Location { get; set; } = "";
        public string PreferredLocation { get; set; } = "";

        public string FavoriteGenres { get; set; } = "";
        public string FavoriteFilms { get; set; } = "";
        public string FavoriteDirectors { get; set; } = "";
        public string UpcomingFilms { get; set; } = "";

        public string LetterboxdId { get; set; } = "";
    }
}
