using TravelAdvisor.ConsoleApp.Models;

namespace TravelAdvisor.ConsoleApp.Helpers
{
    public static class ConsolePrinter
    {
        public static void PrintTravelSummary(TravelSummary summary)
        {
            Console.WriteLine("========================================");
            Console.WriteLine($"Travel Summary for {summary.Location.CityName}, {summary.Location.CountryName}");
            Console.WriteLine("========================================");
            Console.WriteLine("Location:");
            Console.WriteLine($"City: {summary.Location.CityName}");
            Console.WriteLine($"Country: {summary.Location.CountryName}");
            Console.WriteLine($"Country Code: {summary.Location.CountryCode}");
            Console.WriteLine($"Latitude: {summary.Location.Latitude}");
            Console.WriteLine($"Longitude: {summary.Location.Longitude}");
            Console.WriteLine("\nWeather:");
            Console.WriteLine($"Current Temperature: {summary.Weather.Temperature}°C");
            Console.WriteLine($"Wind Speed: {summary.Weather.WindSpeed} km/h");
            Console.WriteLine($"Weather Status: {summary.Weather.Description}");
            Console.WriteLine("\nCountry Info:");
            Console.WriteLine($"Capital: {summary.Country.Capital}");
            Console.WriteLine($"Population: {summary.Country.Population:N0}");
            Console.WriteLine($"Languages: {string.Join(", ", summary.Country.Languages)}");
            Console.WriteLine($"Currency: {summary.Country.CurrencyName} ({summary.Country.CurrencyCode})");

            if (summary.Budget != null)
            {
                Console.WriteLine($"\nBudget: {summary.Budget.OriginalAmount} {summary.Budget.FromCurrency} is approximately {summary.Budget.ConvertedAmount:F2} {summary.Budget.ToCurrency}");
                Console.WriteLine($"Rate: 1 {summary.Budget.FromCurrency} = {summary.Budget.Rate:F4} {summary.Budget.ToCurrency}");
            }
            else
            {
                Console.WriteLine("\nCurrency conversion is not available for this currency.");
            }

            Console.WriteLine($"\nRecommendation: {summary.Recommendation}");
            Console.WriteLine("========================================");
        }
    }
}