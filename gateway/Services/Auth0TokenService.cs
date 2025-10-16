using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Gateway.Services
{
    public class Auth0TokenService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;
        private string? _cachedToken;
        private DateTime _tokenExpiry = DateTime.MinValue;

        public Auth0TokenService(IConfiguration configuration, HttpClient httpClient)
        {
            _configuration = configuration;
            _httpClient = httpClient;
        }

        public async Task<string> GetAccessTokenAsync()
        {
            // Return cached token if still valid
            if (_cachedToken != null && DateTime.UtcNow < _tokenExpiry)
            {
                return _cachedToken;
            }

            var domain = _configuration["Auth0:Domain"];
            var clientId = _configuration["Auth0:ClientId"];
            var clientSecret = _configuration["Auth0:ClientSecret"];
            var audience = _configuration["Auth0:Audience"];

            var tokenRequest = new
            {
                client_id = clientId,
                client_secret = clientSecret,
                audience = audience,
                grant_type = "client_credentials"
            };

            var content = new StringContent(
                JsonSerializer.Serialize(tokenRequest),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync($"{domain}oauth/token", content);
            
            var responseBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Auth0 Response: {responseBody}"); // Debug log
            
            response.EnsureSuccessStatusCode();

            var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseBody);

            if (tokenResponse?.AccessToken != null)
            {
                _cachedToken = tokenResponse.AccessToken;
                // Set expiry to 5 minutes before actual expiry
                _tokenExpiry = DateTime.UtcNow.AddSeconds(tokenResponse.ExpiresIn - 300);
                return _cachedToken;
            }

            throw new Exception("Failed to obtain access token");
        }

        private class TokenResponse
        {
            [JsonPropertyName("access_token")]
            public string? AccessToken { get; set; }
            
            [JsonPropertyName("expires_in")]
            public int ExpiresIn { get; set; }

            [JsonPropertyName("token_type")]
            public string? TokenType { get; set; }
        }
    }
}
