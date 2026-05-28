using TravelAdvisor.ConsoleApp.Exceptions;
using TravelAdvisor.ConsoleApp.Interfaces;
using TravelAdvisor.ConsoleApp.Services;

namespace TravelAdvisor.ConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.Write("Enter your Destination City: ");
            string cityName = Console.ReadLine()?.Trim();

            Console.Write("Enter your Budget Amount: ");
            string budgetAmountInput = Console.ReadLine()?.Trim();
            if (!decimal.TryParse(budgetAmountInput, out decimal budgetAmount))
            {
                Console.WriteLine("Invalid budget amount.");
                return;
            }

            Console.Write("Enter your Budget Currency, example GEL USD, EUR: ");
            string budgetCurrency = Console.ReadLine()?.Trim().ToUpper();

            try
            {
                ITravelAdvisorService travelAdvisorService = new TravelAdvisorService();
                var summary = await travelAdvisorService.CreateTravelSummaryAsync(cityName, budgetAmount, budgetCurrency);
                Helpers.ConsolePrinter.PrintTravelSummary(summary);
            }
            catch (CityNotFoundException ex)
            {
                Console.WriteLine($"City not found: {ex.Message}");
            }
            catch (ApiRequestException ex)
            {
                Console.WriteLine($"API error: {ex.Message}");
            }
            catch (InvalidBudgetException ex)
            {
                Console.WriteLine($"Budget error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }
}