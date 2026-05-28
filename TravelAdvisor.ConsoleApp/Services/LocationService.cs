using System.Text.Json;
using TravelAdvisor.ConsoleApp.Exceptions;
using TravelAdvisor.ConsoleApp.Interfaces;
using TravelAdvisor.ConsoleApp.Models;

namespace TravelAdvisor.ConsoleApp.Services
{
    public class LocationService : ILocationService
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public async Task<Location> GetLocationByCityNameAsync(string cityName)
        {
            string url = $"https://geocoding-api.open-meteo.com/v1/search?name={cityName}&count=1&language=en&format=json";
            HttpResponseMessage response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                throw new ApiRequestException($"Geocoding API error: {response.StatusCode}");
            }
            string json = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;
            if (!root.TryGetProperty("results", out JsonElement results) || results.GetArrayLength() == 0)
            {
                throw new CityNotFoundException($"City '{cityName}' not found.");
            }
            JsonElement first = results[0];
            string city = first.GetProperty("name").GetString();
            string country = first.GetProperty("country").GetString();
            string countryCode = first.GetProperty("country_code").GetString();
            double lat = first.GetProperty("latitude").GetDouble();
            double lon = first.GetProperty("longitude").GetDouble();

            return new Location
            {
                CityName = city,
                CountryName = country,
                CountryCode = countryCode,
                Latitude = lat,
                Longitude = lon
            };
        }
    }
}