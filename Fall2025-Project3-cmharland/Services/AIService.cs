using Azure.AI.OpenAI;
using OpenAI.Chat;
using System.Text.Json.Nodes;
using VaderSharp2;

namespace Fall2025_Project3_cmharland.Services
{
    public class AIService
    {
        private readonly ChatClient _chat;

        public AIService(AzureOpenAIClient client, IConfiguration config)
        {
            var deployment = config["AzureOpenAIDeployment"] ?? throw new InvalidOperationException(
                "Missing AzureOpenAIDeployment in configuration.");
            _chat = client.GetChatClient(deployment);
        }

        // One Call Review Generation
        public async Task<List<(string Review, double Sentiment)>> GetMovieReviewsWithSentimentAsync(
            string title, int year, string genre)
        {

            var messages = new ChatMessage[]
            {
                new SystemChatMessage(
                    "You are a film-review generator. " +
                    "Return a VALID JSON array of exactly 10 objects, each with a property 'review' (string). " +
                    "The response MUST start with '[' and be strictly valid JSON."
                ),
                new UserChatMessage(
                    $"Generate 10 concise reviews (≤120 words each) for the movie '{title}' ({year}), genre '{genre}'. " +
                    "Be varied (some positive, some critical)."
                )
            };

            var result = await _chat.CompleteChatAsync(messages);
            string text = result.Value.Content.FirstOrDefault()?.Text ?? "[]";
            var arr = JsonNode.Parse(text)!.AsArray();

            var analyzer = new SentimentIntensityAnalyzer();
            var output = new List<(string Review, double Sentiment)>();

            foreach (var node in arr)
            {
                string review = node?["review"]?.ToString() ?? "";
                var score = analyzer.PolarityScores(review);
                output.Add((review, score.Compound));
            }

            return output;
        }

        // One Call Tweet Generation
        public async Task<List<(string Username, string Text, double Sentiment)>> GetActorTweetsWithSentimentAsync(string actorName)
        {
            var messages = new ChatMessage[]
            {
            new SystemChatMessage(
                "You represent the Twitter platform. " +
                "Return a VALID JSON array of EXACTLY 20 objects. " +
                "Each object MUST have: \"username\" (string), \"tweet\" (string). " +
                "The response MUST start with '[' and be strictly valid JSON. No extra text."
            ),
            new UserChatMessage(
                $"Generate 20 varied tweets from different users about the actor {actorName}. " +
                "Mix praise, criticism, and neutral observations. Keep each tweet under 200 characters."
            )
            };

            var result = await _chat.CompleteChatAsync(messages);
            string jsonText = result.Value.Content.FirstOrDefault()?.Text ?? "[]";

            JsonArray arr = JsonNode.Parse(jsonText)!.AsArray();

            var analyzer = new SentimentIntensityAnalyzer();
            var output = new List<(string Username, string Text, double Sentiment)>(capacity: 20);

            foreach (var node in arr)
            {
                string user = node?["username"]?.ToString() ?? "";
                string text = node?["tweet"]?.ToString() ?? "";
                var s = analyzer.PolarityScores(text);
                output.Add((user, text, s.Compound));
            }

            return output;
        }
    }
}
