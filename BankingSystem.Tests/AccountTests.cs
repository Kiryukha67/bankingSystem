using BankingSystem;
using BankingSystem.Repositories;
using BankingSystem.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BankingSystem.Tests;

public class AccountTests
{
    private static readonly DateTime Day = new(2026, 12, 5);

    [Fact]
    public void Debit_ValidWithdrawal_ChangesBalance()
    {
        // Arrange — готуємо рахунок і контекст.
        DebitAccount account = new("Дебетовий", 1000m, 5m, 1m, 500m);
        TransactionContext context = new(200m, Day);
        // Act — виконуємо дію.
        TransactionResult result = account.Withdraw(context);
        // Assert — перевіряємо результат.
        Assert.Equal(TransactionStatus.Success, result.Status);
        Assert.Equal(800m, account.Balance);
    }

    [Fact]
    public void Debit_ExactDailyLimit_Succeeds()
    {
        DebitAccount account = new("Дебетовий", 1000m, 5m, 1m, 500m);
        Assert.Equal(TransactionStatus.Success, account.Withdraw(new(500m, Day)).Status);
    }

    [Fact]
    public void Debit_AccumulatedLimit_RejectsWithoutChangingBalance()
    {
        DebitAccount account = new("Дебетовий", 1000m, 5m, 1m, 500m);
        account.Withdraw(new(300m, Day));
        Assert.Equal(TransactionStatus.Rejected, account.Withdraw(new(201m, Day)).Status);
        Assert.Equal(700m, account.Balance);
    }

    [Fact]
    public void Debit_NextDay_ResetsLimit()
    {
        DebitAccount account = new("Дебетовий", 1000m, 5m, 1m, 500m);
        account.Withdraw(new(500m, Day));
        Assert.Equal(TransactionStatus.Success, account.Withdraw(new(500m, Day.AddDays(1))).Status);
    }

    [Fact]
    public void Debit_InsufficientFunds_Rejects()
    {
        DebitAccount account = new("Дебетовий", 100m, 5m, 1m, 500m);
        Assert.Contains("коштів", account.Withdraw(new(101m, Day)).Reason);
        Assert.Equal(100m, account.Balance);
    }

    [Fact]
    public void Withdrawal_ZeroAmount_Rejects()
    {
        DebitAccount account = new("Дебетовий", 100m, 5m, 1m, 500m);
        Assert.Equal(TransactionStatus.Rejected, account.Withdraw(new(0m, Day)).Status);
    }

    [Fact]
    public void Credit_CommissionIncluded_RejectsExcessDebt()
    {
        CreditAccount account = new("Кредитний", 0m, 24m, 1000m, 2m, false);
        Assert.Equal(TransactionStatus.Rejected, account.Withdraw(new(1000m, Day)).Status);
        Assert.Equal(0m, account.Balance);
    }

    [Fact]
    public void Credit_ExactLimitWithCommission_Succeeds()
    {
        CreditAccount account = new("Кредитний", 0m, 24m, 102m, 2m, false);
        Assert.Equal(-102m, account.Withdraw(new(100m, Day)).BalanceAfter);
    }

    [Fact]
    public void Credit_OverdueDebt_BlocksWithdrawal()
    {
        CreditAccount account = new("Кредитний", 0m, 24m, 1000m, 2m, true);
        Assert.Contains("прострочення", account.Withdraw(new(10m, Day)).Reason);
    }

    [Fact]
    public void Deposit_BeforeMaturity_Rejects()
    {
        DepositAccount account = new("Депозит", 1000m, 12m, 6, Day);
        Assert.Equal(TransactionStatus.Rejected, account.Withdraw(new(100m, account.MaturityDate.AddDays(-1))).Status);
    }

    [Fact]
    public void Deposit_OnMaturity_Succeeds()
    {
        DepositAccount account = new("Депозит", 1000m, 12m, 6, Day);
        Assert.Equal(900m, account.Withdraw(new(100m, account.MaturityDate)).BalanceAfter);
    }

    [Fact]
    public void Interest_DifferentAccounts_UseDifferentRules()
    {
        Account[] accounts = { new DebitAccount("Д", 1000m, 5m, 1m, 500m),
            new CreditAccount("К", -1000m, 24m, 2000m, 2m, false), new DepositAccount("В", 1000m, 12m, 6, Day) };
        Assert.Equal(new[] { 50m, 240m, 60m }, accounts.Select(account => account.CalculateInterest()).ToArray());
    }

    [Fact]
    public void AddFunds_NegativeAmount_DoesNotChangeBalance()
    {
        DebitAccount account = new("Д", 100m, 5m, 1m, 500m);
        Assert.Equal(TransactionStatus.Rejected, account.AddFunds(-10m).Status);
        Assert.Equal(100m, account.Balance);
    }
}

public class AccountServiceTests
{
    private static AccountForm Form(string name = "Основний") => new(name, AccountKind.Debit, 1000m, 5m, 500m, 1m, 0m, false, 0, DateTime.Today);
    private static AccountService Service(InMemoryRepository<Account> repository) => new(repository, NullLogger<AccountService>.Instance);

    [Fact]
    public void Save_ValidForm_AddsAccount()
    {
        InMemoryRepository<Account> fake = new();
        Account account = Service(fake).Save(Form());
        Assert.Same(account, fake.GetById(account.Id));
    }

    [Fact]
    public void Save_EmptyName_ThrowsWithoutAdding()
    {
        InMemoryRepository<Account> fake = new();
        Assert.Throws<ArgumentException>(() => Service(fake).Save(Form(" ")));
        Assert.Empty(fake.GetAll());
    }

    [Fact]
    public void Save_NegativeDebitBalance_Throws()
    {
        Assert.Throws<ArgumentException>(() => Service(new()).Save(Form() with { Balance = -1m }));
    }

    [Fact]
    public void Search_NoMatches_ReturnsEmpty()
    {
        InMemoryRepository<Account> fake = new();
        AccountService service = Service(fake);
        service.Save(Form());
        Assert.Empty(service.GetAll("ZZZ"));
    }

    [Fact]
    public void Delete_LastAccount_LeavesEmptyRepository()
    {
        InMemoryRepository<Account> fake = new();
        AccountService service = Service(fake);
        service.Delete(service.Save(Form()).Id);
        Assert.Empty(service.GetAll());
    }

    [Fact]
    public void Edit_PreservesDailyWithdrawalState()
    {
        AccountService service = Service(new());
        Account account = service.Save(Form());
        service.Transact(account.Id, new(300m, DateTime.Today), true);
        service.Save(Form("Нова назва") with { Balance = 700m }, account.Id);
        Assert.Equal(TransactionStatus.Rejected, service.Transact(account.Id, new(201m, DateTime.Today), true).Status);
    }

    [Fact]
    public void Transaction_StorageFailure_DoesNotMutateOriginal()
    {
        FailingRepository fake = new();
        AccountService service = Service(fake);
        Account account = service.Save(Form());
        fake.FailWrites = true;
        Assert.Throws<IOException>(() => service.Transact(account.Id, new(100m, DateTime.Today), true));
        Assert.Equal(1000m, fake.GetById(account.Id)!.Balance);
    }

    [Fact]
    public void Edit_ChangesNameAndKeepsId()
    {
        AccountService service = Service(new());
        Account account = service.Save(Form());
        Account updated = service.Save(Form("Змінений"), account.Id);
        Assert.Equal(account.Id, updated.Id);
        Assert.Equal("Змінений", service.GetAll().Single().Name);
    }

    private sealed class FailingRepository : InMemoryRepository<Account>
    {
        public bool FailWrites { get; set; }
        protected override void Commit(List<Account> items)
        {
            if (FailWrites) { throw new IOException("Тестова відсутність доступу до файлу."); }
            base.Commit(items);
        }
    }
}
