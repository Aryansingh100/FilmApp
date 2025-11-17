namespace DatingApp.Models
{
    public class Profile
    {
        public int Id { get; set; }

        // Basic Info
        public string? Name { get; set; }
        public string? Location { get; set; } // city name or postal region
        public int DistancePreference { get; set; } // max distance (km)

        // Film preferences
        public List<string> FavoriteGenres { get; set; } = new();
        public List<string> FavoriteFilms { get; set; } = new();
        public List<string> FavoriteDirectors { get; set; } = new();

        public List<string> UpcomingFilms { get; set; } = new();

        // Optional
        public string? LetterboxdId { get; set; }

        // Match tracking
        public List<Match> SentMatches { get; set; } = new();
        public List<Match> ReceivedMatches { get; set; } = new();
    }

    public class Match
    {
        public int Id { get; set; }
        public int FromProfileId { get; set; }
        public int ToProfileId { get; set; }
        public bool Accepted { get; set; }

        public Profile? FromProfile { get; set; }
        public Profile? ToProfile { get; set; }
    }
}
