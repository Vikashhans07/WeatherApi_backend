using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using WeatherApi_backend.Model;

namespace WeatherApi_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _httpClient;

        public WeatherController(IConfiguration config, IHttpClientFactory httpClientFactory)
        {
            _config = config;
            _httpClient = httpClientFactory.CreateClient();
        }

        [HttpGet("{city}")]
        public async Task<IActionResult> GetWeather(string city)
        {
            var apiKey = _config["OpenWeatherMap:ApiKey"];
            var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={apiKey}&units=metric";

            try
            {
                // Make the HTTP request
                var apiResponse = await _httpClient.GetAsync(url);

                // Check if request failed
                if (!apiResponse.IsSuccessStatusCode)
                {
                    return StatusCode((int)apiResponse.StatusCode, "Error fetching weather data");
                }

                // Read the response as string
                var jsonString = await apiResponse.Content.ReadAsStringAsync();

                // Parse JSON
                var json = JObject.Parse(jsonString);

                // Create model
                var weatherData = new WeatherResponse
                {
                    City = json["name"]?.ToString(),
                    Temperature = double.Parse(json["main"]?["temp"]?.ToString() ?? "0"),
                    Description = json["weather"]?[0]?["description"]?.ToString(),
                    Humidity = int.Parse(json["main"]?["humidity"]?.ToString() ?? "0"),
                    WindSpeed = double.Parse(json["wind"]?["speed"]?.ToString() ?? "0")
                };

                return Ok(weatherData);
            }
            catch
            {
                return StatusCode(500, "Failed to fetch weather data");
            }
        }
    }
}
