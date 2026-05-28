namespace TravelAdvisor.ConsoleApp.Interfaces
{
    public interface ICurrencyService
    {
        Task<Models.CurrencyConversionResult> ConvertAsync(decimal amount, string fromCurrency, string toCurrency);
    }
}