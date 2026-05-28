namespace TravelAdvisor.ConsoleApp.Models
{
    public class CountryInfo
    {
        public string Name { get; set; }
        public string Capital { get; set; }
        public long Population { get; set; }
        public List<string> Languages { get; set; }
        public string CurrencyCode { get; set; }
        public string CurrencyName { get; set; }
    }
}