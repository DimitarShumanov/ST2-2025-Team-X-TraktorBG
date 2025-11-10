using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TractorBG.Services
{
    public class ChatService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public ChatService(string apiKey)
        {
            _httpClient = new HttpClient();
            _apiKey = apiKey;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        public async Task<string> GetChatResponse(string userMessage)
        {
            var payload = new
            {
                model = "gpt-4o-mini", // or "gpt-4-turbo"
                messages = new[]
                {
            new { role = "system", content = "You are a helpful assistant." },
            new { role = "user", content = userMessage }
                }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
            var responseString = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(responseString);

            // ✅ Check if an error was returned
            if (doc.RootElement.TryGetProperty("error", out JsonElement error))
            {
                string errorMessage = error.GetProperty("message").GetString();
                return $"⚠️ OpenAI API Error: {errorMessage}";
            }

            // ✅ Handle normal success response
            if (doc.RootElement.TryGetProperty("choices", out JsonElement choices))
            {
                return choices[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString()
                    .Trim();
            }

            // Fallback if neither property is found
            return "⚠️ Unexpected API response: " + responseString;
        }

    }
}
