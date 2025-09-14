using System.ComponentModel;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using Newtonsoft.Json;

namespace WeatherDashboard.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private readonly string _apiKey = System.Environment.GetEnvironmentVariable("openweathermap_api_key") 
            ?? throw new System.InvalidOperationException("Environment variable 'openweathermap_api_key' is not set.");

        public async Task<WeatherResponse> GetWeatherAsync((int, int) lat, (int, int) lon)
        {
            string url = $"https://api.openweathermap.org/data/3.0/onecall?lat={lat}&lon={lon}&appid={_apiKey}";
            var response = await _httpClient.GetStringAsync(url);
            var weatherResponse = JsonConvert.DeserializeObject<WeatherResponse>(response);
            if (weatherResponse == null)
                throw new JsonException("Failed to deserialize weather response.");
            return weatherResponse;
        }

    }

    public class WeatherResponse
    {
        public Main main { get; set; } = new Main();
        public Wind wind { get; set; } = new Wind();
        public Weather[] weather { get; set; } = new Weather[0];
    }

    public class Main { public float temp { get; set; } = 0; }
    public class Wind { public float speed { get; set; } = 0; }
    public class Weather { public string description { get; set; } = string.Empty; }
}