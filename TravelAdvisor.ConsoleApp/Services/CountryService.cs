using System.Text.Json;
using TravelAdvisor.ConsoleApp.Exceptions;
using TravelAdvisor.ConsoleApp.Interfaces;
using TravelAdvisor.ConsoleApp.Models;

namespace TravelAdvisor.ConsoleApp.Services
{
    public class CountryService : ICountryService
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public async Task<CountryInfo> GetCountryInfoAsync(string countryName)
        {
            string url = $"https://restcountries.com/v3.1/name/{countryName}?fullText=true";
            HttpResponseMessage response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                throw new ApiRequestException($"Country API error: {response.StatusCode}");
            }
            string json = await response.Content.ReadAsStringAsync();
            JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement[0];

            string name = root.GetProperty("name").GetProperty("common").GetString();
            string capital = root.GetProperty("capital")[0].GetString();
            long population = root.GetProperty("population").GetInt64();

            List<string> languages = new List<string>();
            JsonElement langs = root.GetProperty("languages");
            foreach (JsonProperty prop in langs.EnumerateObject())
            {
                languages.Add(prop.Value.GetString());
            }

            JsonElement currencies = root.GetProperty("currencies");
            string currencyCode = "";
            string currencyName = "";
            foreach (JsonProperty prop in currencies.EnumerateObject())
            {
                currencyCode = prop.Name;
                currencyName = prop.Value.GetProperty("name").GetString();
                break;
            }

            return new CountryInfo
            {
                Name = name,
                Capital = capital,
                Population = population,
                Languages = languages,
                CurrencyCode = currencyCode,
                CurrencyName = currencyName
            };
        }
    }
}