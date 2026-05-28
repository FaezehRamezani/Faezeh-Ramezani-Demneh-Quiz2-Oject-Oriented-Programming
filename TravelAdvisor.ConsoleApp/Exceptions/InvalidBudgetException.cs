namespace TravelAdvisor.ConsoleApp.Exceptions
{
    public class InvalidBudgetException : Exception
    {
        public InvalidBudgetException() { }
        public InvalidBudgetException(string message) : base(message) { }
        public InvalidBudgetException(string message, Exception inner) : base(message, inner) { }
    }
}