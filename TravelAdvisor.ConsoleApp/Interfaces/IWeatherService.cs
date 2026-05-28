namespace TravelAdvisor.ConsoleApp.Interfaces
{
    public interface IWeatherService
    {
        Task<Models.WeatherInfo> GetWeatherAsync(double latitude, double longitude);
    }
}