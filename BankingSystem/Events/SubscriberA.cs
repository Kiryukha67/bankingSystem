namespace BankingSystem.Events;

public class SubscriberA
{
    private readonly Action<string> output;

    public SubscriberA(Action<string> output)
    {
        this.output = output;
    }

    public void HandleNotify(string message)
    {
        output($"Підписник A: {message}");
    }

    public void HandleData(object? sender, DataEventArgs data)
    {
        output($"Підписник A: {data.Message}, сума {data.Amount:F2} грн");
    }
}
