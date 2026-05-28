namespace TravelAdvisor.ConsoleApp.Models
{
    public class TravelSummary
    {
        public Location Location { get; set; }
        public WeatherInfo Weather { get; set; }
        public CountryInfo Country { get; set; }
        public CurrencyConversionResult Budget { get; set; }
        public string Recommendation { get; set; }
    }
}