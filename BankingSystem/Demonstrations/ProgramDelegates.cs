using BankingSystem.Events;

namespace BankingSystem;

internal static class ProgramDelegates
{
    public static void Run()
    {
        Console.WriteLine("=== ЛР №5: ДЕЛЕГАТИ, ПОДІЇ, ЛЯМБДА ===");
        Publisher publisher = new();
        SubscriberA subscriberA = new(Console.WriteLine);
        SubscriberB subscriberB = new();

        // Помилковий підписник навмисно перший: решта все одно працюють.
        publisher.OnNotify += subscriberB.HandleNotify;
        publisher.OnNotify += subscriberA.HandleNotify;
        publisher.OnNotify += message => Console.WriteLine($"Лямбда: {message}");
        publisher.DataReceived += subscriberB.HandleData;
        publisher.DataReceived += subscriberA.HandleData;
        publisher.DataReceived += (sender, data) => Console.WriteLine($"Лямбда отримала {data.Amount:F2} грн");

        foreach (string error in publisher.Notify("Перша банківська операція"))
        {
            Console.WriteLine($"Перехоплено: {error}");
        }
        foreach (string error in publisher.RaiseData("Поповнення", 500m))
        {
            Console.WriteLine($"Перехоплено: {error}");
        }

        publisher.OnNotify -= subscriberA.HandleNotify;
        publisher.DataReceived -= subscriberA.HandleData;
        Console.WriteLine("Підписника A відписано. Далі він не отримує повідомлення:");
        foreach (string error in publisher.Notify("Друга банківська операція"))
        {
            Console.WriteLine($"Перехоплено: {error}");
        }
        foreach (string error in publisher.RaiseData("Зняття", 100m))
        {
            Console.WriteLine($"Перехоплено: {error}");
        }
    }
}
