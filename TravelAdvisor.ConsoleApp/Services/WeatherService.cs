using System.Text.Json;
using TravelAdvisor.ConsoleApp.Exceptions;
using TravelAdvisor.ConsoleApp.Helpers;
using TravelAdvisor.ConsoleApp.Interfaces;
using TravelAdvisor.ConsoleApp.Models;

namespace TravelAdvisor.ConsoleApp.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public async Task<WeatherInfo> GetWeatherAsync(double latitude, double longitude)
        {
            string url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current_weather=true";
            HttpResponseMessage response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                throw new ApiRequestException($"Weather API error: {response.StatusCode}");
            }
            string json = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement current = doc.RootElement.GetProperty("current_weather");
            double temp = current.GetProperty("temperature").GetDouble();
            double wind = current.GetProperty("windspeed").GetDouble();
            int code = current.GetProperty("weathercode").GetInt32();
            string desc = WeatherCodeHelper.GetDescription(code);

            return new WeatherInfo
            {
                Temperature = temp,
                WindSpeed = wind,
                WeatherCode = code,
                Description = desc
            };
        }
    }
}