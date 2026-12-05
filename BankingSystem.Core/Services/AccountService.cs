using System.Text.Json;
using BankingSystem.Repositories;
using Microsoft.Extensions.Logging;

namespace BankingSystem.Services;

public class AccountService : IAccountService
{
    private readonly IRepository<Account> repository;
    private readonly ILogger<AccountService> logger;

    public AccountService(IRepository<Account> repository, ILogger<AccountService> logger)
    {
        this.repository = repository;
        this.logger = logger;
    }

    public IReadOnlyList<Account> GetAll(string search = "")
    {
        return repository.GetAll().Where(account => account.Name.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)
            || account.Id.ToString() == search.Trim()).OrderBy(account => account.Id).ToArray();
    }

    public Account Save(AccountForm form, int? id = null)
    {
        Validate(form);
        Account account = form.Kind switch
        {
            AccountKind.Debit => new DebitAccount(form.Name.Trim(), form.Balance, form.Rate, form.CashbackRate, form.Limit),
            AccountKind.Credit => new CreditAccount(form.Name.Trim(), form.Balance, form.Rate, form.Limit, form.FeeRate, form.Overdue),
            AccountKind.Deposit => new DepositAccount(form.Name.Trim(), form.Balance, form.Rate, form.TermMonths, form.OpeningDate),
            _ => throw new ArgumentException("Невідомий тип рахунку.")
        };
        if (id is not null)
        {
            Account previous = Find(id.Value);
            if (previous.GetType() != account.GetType())
            {
                throw new ArgumentException("Тип наявного рахунку змінювати не можна.");
            }
            account.Id = previous.Id;
            if (account is DebitAccount debit && previous is DebitAccount oldDebit)
            {
                if (form.Limit < oldDebit.WithdrawnToday)
                {
                    throw new ArgumentException("Новий ліміт менший за вже зняту за останній день суму.");
                }
                debit.LastWithdrawalDate = oldDebit.LastWithdrawalDate;
                debit.WithdrawnToday = oldDebit.WithdrawnToday;
            }
        }
        Persist(() => { if (id is null) { repository.Add(account); } else { repository.Update(account); } });
        logger.LogInformation("{Action}: Id={Id}, Type={Type}", id is null ? "AccountCreated" : "AccountUpdated", account.Id, form.Kind);
        return account;
    }

    private static void Validate(AccountForm form)
    {
        if (string.IsNullOrWhiteSpace(form.Name) || form.Name.Length > 80)
        {
            throw new ArgumentException("Назва обов'язкова та має містити не більше 80 символів.");
        }
        if ((form.Balance < -1_000_000_000m || form.Balance > 1_000_000_000m) || form.Rate < 0m || form.Rate > 100m)
        {
            throw new ArgumentException("Перевірте баланс (до 1 млрд грн) і ставку (0–100%).");
        }
        if (form.Kind != AccountKind.Credit && form.Balance < 0m)
        {
            throw new ArgumentException("Цей рахунок не може мати від'ємний баланс.");
        }
        if (form.Kind == AccountKind.Debit && (form.Limit <= 0m || form.Limit > 1_000_000_000m || form.CashbackRate < 0m || form.CashbackRate > 100m))
        {
            throw new ArgumentException("Добовий ліміт має бути додатним, кешбек — від 0 до 100%.");
        }
        if (form.Kind == AccountKind.Credit && (form.Limit < 0m || form.Limit > 1_000_000_000m
            || form.Balance < -form.Limit || form.FeeRate < 0m || form.FeeRate > 100m))
        {
            throw new ArgumentException("Перевірте кредитний ліміт, початковий борг і комісію (0–100%).");
        }
        if (form.Kind == AccountKind.Deposit && (form.TermMonths < 1 || form.TermMonths > 120
            || form.OpeningDate.Year > 9989))
        {
            throw new ArgumentException("Строк депозиту — 1–120 місяців; перевірте дату відкриття.");
        }
    }

    public void Delete(int id)
    {
        Account account = Find(id);
        Persist(() => repository.Remove(account));
        logger.LogInformation("AccountDeleted: Id={Id}", id);
    }

    public TransactionResult Transact(int id, TransactionContext context, bool withdraw)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (context.Amount > 1_000_000_000m || context.Amount != decimal.Round(context.Amount, 2))
        {
            throw new ArgumentException("Сума — до 1 млрд грн, не більше двох знаків після коми.");
        }
        // Працюємо з копією: помилка запису не змінить об'єкт у репозиторії.
        Account account = JsonSerializer.Deserialize<Account>(JsonSerializer.Serialize<Account>(Find(id)))!;
        TransactionResult result = withdraw ? ((ITransactable)account).Withdraw(context) : account.AddFunds(context.Amount);
        if (result.Status == TransactionStatus.Success)
        {
            Persist(() => repository.Update(account));
            logger.LogInformation("TransactionCompleted: Id={Id}, Operation={Operation}", id, withdraw ? "Withdraw" : "AddFunds");
        }
        else
        {
            logger.LogWarning("TransactionRejected: Id={Id}, Reason={Reason}", id, result.Reason);
        }
        return result;
    }

    public decimal CalculateInterest(int id)
    {
        decimal interest = Find(id).CalculateInterest();
        logger.LogInformation("InterestCalculated: Id={Id}", id);
        return interest;
    }

    private Account Find(int id)
    {
        return repository.GetById(id) ?? throw new KeyNotFoundException("Рахунок не знайдено.");
    }

    private void Persist(Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            logger.LogError(exception, "StorageFailed: не вдалося зберегти зміни");
            throw;
        }
    }
}

