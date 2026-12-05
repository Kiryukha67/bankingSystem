using BankingSystem.Configuration;
using BankingSystem.Managers;
using BankingSystem.Repositories;

namespace BankingSystem;

internal static class ProgramLabs
{
    public static IRepository<Account> CreateRepository(string configPath)
    {
        AppConfig config = ConfigReader.Read(configPath);
        string dataPath = Path.GetFullPath(config.Storage.Path, Path.GetDirectoryName(Path.GetFullPath(configPath))!);
        IRepository<Account> repository;
        switch (config.Storage.Type)
        {
            case "InMemory":
                repository = new InMemoryRepository<Account>();
                break;
            case "Json":
                repository = new JsonRepository<Account>(dataPath);
                break;
            case "Xml":
                repository = new XmlRepository<Account>(dataPath);
                break;
            default:
                throw new ArgumentException("Невідомий Storage.Type: використайте InMemory, Json або Xml.");
        }
        return repository;
    }

    private static List<Account> CreateSamples()
    {
        return new()
        {
            new DebitAccount("Дебетовий", 5000m, 5m, 1m, 1000m),
            new CreditAccount("Кредитний", -2000m, 24m, 5000m, 2m, false),
            new DepositAccount("Депозит", 10000m, 12m, 6, new DateTime(2026, 5, 5))
        };
    }

    private static void Show(IEnumerable<IBankAccount> accounts)
    {
        foreach (IBankAccount account in accounts)
        {
            Console.WriteLine($"№{account.Id}: {account.Name}, {account.Balance:F2} грн ({account.GetType().Name})");
        }
    }

    public static void RunRepository(string configPath)
    {
        IRepository<Account> repository = CreateRepository(configPath);
        BankManager manager = new(repository);
        Console.WriteLine("=== ЛР №3–4: REPOSITORY, MANAGER, LINQ, ФАЙЛИ ===");
        Console.WriteLine($"Сховище: {repository.GetType().Name}");
        Console.WriteLine($"Завантажено рахунків: {manager.GetAll().Count()}");
        if (!manager.GetAll().Any())
        {
            foreach (Account account in CreateSamples())
            {
                repository.Add(account);
            }
        }
        Show(manager.GetAll());
        IBankAccount first = manager.GetAll().First();
        Console.WriteLine($"Пошук за Id {first.Id}: {manager.GetById(first.Id)?.Name}");
        first.Name = "Оновлений рахунок";
        manager.Update(first);
        Console.WriteLine("Оновлення назви збережено.");
        Console.WriteLine("Сортування за балансом:");
        Show(manager.SortByBalance());
        Console.WriteLine("Фільтрація: баланс від 0 грн:");
        Show(manager.FilterByMinimumBalance(0m));
        Console.WriteLine($"Загальний борг: {manager.GetTotalDebt():F2} грн");
        Account temporary = new DebitAccount("Тимчасовий рахунок", 100m, 0m, 0m, 100m);
        repository.Add(temporary);
        Console.WriteLine($"CRUD: тимчасовий рахунок додано; видалено: {repository.Remove(temporary)}");
        Console.WriteLine($"Рахунків після CRUD: {repository.GetAll().Count()}");
    }
}


