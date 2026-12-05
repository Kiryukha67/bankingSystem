namespace BankingSystem.Events;

public class DataEventArgs : EventArgs
{
    public string Message { get; }
    public decimal Amount { get; }

    public DataEventArgs(string message, decimal amount)
    {
        Message = message;
        Amount = amount;
    }
}
