namespace BankingSystem.Events;

public class SubscriberB
{
    public void HandleNotify(string message)
    {
        throw new InvalidOperationException("Помилка підписника B (Notify).");
    }

    public void HandleData(object? sender, DataEventArgs data)
    {
        throw new InvalidOperationException("Помилка підписника B (DataReceived).");
    }
}

