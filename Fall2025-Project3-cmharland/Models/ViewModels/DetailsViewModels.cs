namespace Fall2025_Project3_cmharland.Models.ViewModels
{
    public class ActorDetailsViewModel
    {
        public Actor Actor { get; set; }
        public List<Movie> Movies { get; set; }
        public List<(string Username, string Text, double Sentiment)> Tweets { get; set; } = new();
        public double AverageTweetSentiment { get; set; }
        public string? AiError { get; set; }
    }
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = default!;
        public List<Actor> Actors { get; set; } = new();
        public List<(string Review, double Sentiment)> ReviewsWithSentiment { get; set; } = new();
        public double AverageSentiment { get; set; }
        public string? AiError { get; set; }
    }
}
