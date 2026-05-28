using System.Text.Json;
using TravelAdvisor.ConsoleApp.Exceptions;
using TravelAdvisor.ConsoleApp.Interfaces;
using TravelAdvisor.ConsoleApp.Models;

namespace TravelAdvisor.ConsoleApp.Services
{
    public class CurrencyService : ICurrencyService
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public async Task<CurrencyConversionResult> ConvertAsync(decimal amount, string fromCurrency, string toCurrency)
        {
            string url = $"https://api.frankfurter.app/latest?amount={amount}&from={fromCurrency}&to={toCurrency}";
            HttpResponseMessage response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                throw new ApiRequestException($"Currency API error: {response.StatusCode}");
            }
            string json = await response.Content.ReadAsStringAsync();
            using JsonDocument doc = JsonDocument.Parse(json);
            JsonElement root = doc.RootElement;
            if (!root.TryGetProperty("rates", out JsonElement rates) || rates.ValueKind == JsonValueKind.Null || rates.GetProperty(toCurrency).ValueKind == JsonValueKind.Null)
            {
                throw new ApiRequestException("Currency conversion not available for this currency pair.");
            }
            decimal converted = rates.GetProperty(toCurrency).GetDecimal();
            decimal rate = converted / amount;

            return new CurrencyConversionResult
            {
                OriginalAmount = amount,
                FromCurrency = fromCurrency,
                ConvertedAmount = converted,
                ToCurrency = toCurrency,
                Rate = rate
            };
        }
    }
}