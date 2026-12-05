namespace BankingSystem.Events;

public class Publisher
{
    public event MyHandler? OnNotify;
    public event EventHandler<DataEventArgs>? DataReceived;

    public IReadOnlyList<string> Notify(string message)
    {
        List<string> errors = new();
        MyHandler? handlers = OnNotify;
        if (handlers is not null)
        {
            foreach (MyHandler handler in handlers.GetInvocationList())
            {
                try
                {
                    handler(message);
                }
                catch (Exception exception)
                {
                    // Ізолюємо помилку зовнішнього підписника, не зупиняючи решту.
                    errors.Add(exception.Message);
                }
            }
        }
        return errors;
    }

    public IReadOnlyList<string> RaiseData(string message, decimal amount)
    {
        List<string> errors = new();
        EventHandler<DataEventArgs>? handlers = DataReceived;
        if (handlers is not null)
        {
            DataEventArgs data = new(message, amount);
            foreach (EventHandler<DataEventArgs> handler in handlers.GetInvocationList())
            {
                try
                {
                    handler(this, data);
                }
                catch (Exception exception)
                {
                    errors.Add(exception.Message);
                }
            }
        }
        return errors;
    }
}

