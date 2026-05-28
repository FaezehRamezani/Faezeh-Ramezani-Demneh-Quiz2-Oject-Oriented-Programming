using TravelAdvisor.ConsoleApp.Exceptions;
using TravelAdvisor.ConsoleApp.Interfaces;
using TravelAdvisor.ConsoleApp.Models;

namespace TravelAdvisor.ConsoleApp.Services
{
    public class TravelAdvisorService : ITravelAdvisorService
    {
        private readonly ILocationService _locationService;
        private readonly IWeatherService _weatherService;
        private readonly ICountryService _countryService;
        private readonly ICurrencyService _currencyService;

        public TravelAdvisorService()
        {
            _locationService = new LocationService();
            _weatherService = new WeatherService();
            _countryService = new CountryService();
            _currencyService = new CurrencyService();
        }

        public async Task<TravelSummary> CreateTravelSummaryAsync(string cityName, decimal budget, string budgetCurrency)
        {
            if (budget < 0)
            {
                throw new InvalidBudgetException("Budget amount cannot be negative.");
            }

            Location location = await _locationService.GetLocationByCityNameAsync(cityName);
            WeatherInfo weather = await _weatherService.GetWeatherAsync(location.Latitude, location.Longitude);
            CountryInfo country = await _countryService.GetCountryInfoAsync(location.CountryName);

            CurrencyConversionResult conversion = null;
            try
            {
                conversion = await _currencyService.ConvertAsync(budget, budgetCurrency, country.CurrencyCode);
            }
            catch (ApiRequestException)
            {
                conversion = null;
            }

            string recommendation = GenerateRecommendation(weather.Temperature, weather.Description);

            return new TravelSummary
            {
                Location = location,
                Weather = weather,
                Country = country,
                Budget = conversion,
                Recommendation = recommendation
            };
        }

        private string GenerateRecommendation(double temperature, string description)
        {
            string rec = "";
            if (temperature < 5)
            {
                rec = "It is cold. Take warm clothes.";
            }
            else if (temperature >= 5 && temperature <= 20)
            {
                rec = "Weather is moderate. Take a jacket.";
            }
            else if (temperature > 20)
            {
                rec = "Weather is warm. Good for walking.";
            }

            if (description.Contains("Rain", StringComparison.OrdinalIgnoreCase))
            {
                rec += " Take an umbrella.";
            }
            return rec.Trim();
        }
    }
}