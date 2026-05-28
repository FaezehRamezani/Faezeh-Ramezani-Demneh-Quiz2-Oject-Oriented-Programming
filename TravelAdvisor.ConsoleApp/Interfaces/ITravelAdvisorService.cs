namespace TravelAdvisor.ConsoleApp.Interfaces
{
    public interface ITravelAdvisorService
    {
        Task<Models.TravelSummary> CreateTravelSummaryAsync(string cityName, decimal budget, string budgetCurrency);
    }
}