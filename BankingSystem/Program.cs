using System.Globalization;
using System.Text;
using System.Text.Json;
using BankingSystem.Repositories;

namespace BankingSystem;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;
        string configPath = args.Length > 1 ? args[1]
            : File.Exists("appsettings.json") ? "appsettings.json" : Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        try
        {
            switch (args.FirstOrDefault())
            {
                case "lab3":
                case "lab4":
                    ProgramLabs.RunRepository(configPath);
                    break;
                case "lab5":
                    ProgramDelegates.Run();
                    await ProgramAsync.RunAsync(configPath);
                    break;
                case null:
                case "lab2":
                    RunBank(configPath);
                    break;
                default:
                    Console.WriteLine("Використайте: dotnet run або dotnet run -- lab3 / lab4 / lab5.");
                    break;
            }
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("\nВведення завершено.");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException
            or JsonException or InvalidOperationException or ArgumentException)
        {
            Console.WriteLine($"Помилка: {exception.Message}");
            Console.WriteLine("Перевірте введені дані, конфігурацію та доступ до файлу.");
            Environment.ExitCode = 1;
        }
    }

    private static void RunBank(string configPath)
    {
        IRepository<Account> repository = ProgramLabs.CreateRepository(configPath);
        Console.WriteLine("=== БАНКІВСЬКА СИСТЕМА ===");
        Console.WriteLine("Дробові числа: 100,50 або 100.50. Дати: дд.мм.рррр.");
        Console.WriteLine("\nДебетовий рахунок:");
        DebitAccount debit = new("Дебетовий", ReadNumber("Баланс: "), ReadNumber("Ставка, %: ", 0m, 100m),
            ReadNumber("Кешбек, %: ", 0m, 100m), ReadNumber("Добовий ліміт: ", 0.01m));
        Console.WriteLine("\nКредитний рахунок:");
        decimal creditLimit = ReadNumber("Кредитний ліміт: ");
        CreditAccount credit = new("Кредитний", ReadNumber("Баланс (борг — зі знаком мінус): ", -creditLimit),
            ReadNumber("Ставка, %: ", 0m, 100m), creditLimit, ReadNumber("Комісія, %: ", 0m, 100m), ReadOverdue());
        Console.WriteLine("\nДепозит:");
        decimal depositBalance = ReadNumber("Баланс: ");
        decimal depositRate = ReadNumber("Ставка, %: ", 0m, 100m);
        DateTime openingDate = ReadDate("Дата відкриття (до грудня 9999 року): ");
        while (openingDate.Year == 9999 && openingDate.Month == 12)
        {
            openingDate = ReadDate("Уведіть ранішу дату відкриття: ");
        }
        int maximumTerm = (9999 - openingDate.Year) * 12 + 12 - openingDate.Month;
        int term;
        while (!int.TryParse(ReadInput("Строк у місяцях: "), out term) || term < 1 || term > maximumTerm)
        {
            Console.WriteLine($"Потрібне ціле число від 1 до {maximumTerm}.");
        }
        DepositAccount deposit = new("Депозит", depositBalance, depositRate, term, openingDate);
        Account[] accounts = { debit, credit, deposit };
        ITransactable[] transactableAccounts = { debit, credit, deposit };
        Console.WriteLine("\nРозрахунок відсотків:");
        foreach (Account account in accounts)
        {
            Console.WriteLine($"№{account.Id} {account.Name}: {account.CalculateInterest():F2} грн");
        }
        decimal addition = ReadNumber("\nПоповнення кожного рахунку (0 — пропустити): ");
        if (addition > 0m)
        {
            foreach (Account account in accounts)
            {
                ShowResult(account.Name, account.AddFunds(addition));
            }
        }
        Console.WriteLine("\nСпроба зняття коштів:");
        DateTime date = ReadDate("Дата операції: ");
        while (date < openingDate)
        {
            date = ReadDate("Дата не може передувати відкриттю депозиту. Повторіть: ");
        }
        TransactionContext context = new(ReadNumber("Сума для всіх рахунків: ", 0.01m), date);
        for (int index = 0; index < accounts.Length; index++)
        {
            ShowResult(accounts[index].Name, transactableAccounts[index].Withdraw(context));
        }
        if (date < deposit.MaturityDate)
        {
            Console.WriteLine($"\nПовторне зняття депозиту в дату виплати {deposit.MaturityDate:dd.MM.yyyy}:");
            ShowResult(deposit.Name, deposit.Withdraw(new(context.Amount, deposit.MaturityDate)));
        }
        foreach (Account account in accounts)
        {
            repository.Add(account);
        }
        Console.WriteLine("Рахунки додано до вибраного сховища.");
    }

    private static string ReadInput(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }

    private static decimal ReadNumber(string prompt, decimal minimum = 0m, decimal maximum = 1_000_000_000_000m)
    {
        while (true)
        {
            if (decimal.TryParse(ReadInput(prompt).Replace(',', '.'),
                NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
                out decimal value) && value >= minimum && value <= maximum)
            {
                return value;
            }
            Console.WriteLine($"Уведіть число від {minimum:F2} до {maximum:F2}.");
        }
    }

    private static DateTime ReadDate(string prompt)
    {
        while (true)
        {
            if (DateTime.TryParseExact(ReadInput(prompt), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime date))
            {
                return date;
            }
            Console.WriteLine("Потрібна дата у форматі дд.мм.рррр.");
        }
    }

    private static bool ReadOverdue()
    {
        while (true)
        {
            string answer = ReadInput("Є прострочення? (так/ні): ").ToLowerInvariant();
            if (answer == "так" || answer == "ні")
            {
                return answer == "так";
            }
            Console.WriteLine("Уведіть так або ні.");
        }
    }

    private static void ShowResult(string name, TransactionResult result)
    {
        string status = result.Status == TransactionStatus.Success ? "успішно" : "відхилено";
        Console.WriteLine($"{name}: {status}. {result.Reason} Баланс: {result.BalanceAfter:F2} грн");
    }
}
