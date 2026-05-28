namespace TravelAdvisor.ConsoleApp.Interfaces
{
    public interface ICountryService
    {
        Task<Models.CountryInfo> GetCountryInfoAsync(string countryName);
    }
}