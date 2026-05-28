namespace TravelAdvisor.ConsoleApp.Interfaces
{
    public interface ILocationService
    {
        Task<Models.Location> GetLocationByCityNameAsync(string cityName);
    }
}