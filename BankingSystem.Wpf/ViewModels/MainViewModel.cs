using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BankingSystem.Services;
using BankingSystem.Wpf.Infrastructure;
using Microsoft.Extensions.Logging;

namespace BankingSystem.Wpf.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly IAccountService service;
    private readonly ILogger<MainViewModel> logger;
    private Account? selectedAccount;
    private string name = "", balanceText = "5000", rateText = "5", limitText = "1000";
    private string cashbackText = "1", feeText = "2", termText = "6", amountText = "500", searchText = "";
    private string statusMessage = "Додайте рахунок або виберіть наявний у списку.";
    private int kindIndex;
    private bool overdue, isError;
    private DateTime? openingDate = DateTime.Today, operationDate = DateTime.Today;

    public ObservableCollection<Account> Accounts { get; } = new();
    public string[] AccountTypes { get; } = new[] { "Дебетовий", "Кредитний", "Депозит" };
    public string Name { get => name; set => Set(ref name, value); }
    public string BalanceText { get => balanceText; set => Set(ref balanceText, value); }
    public string RateText { get => rateText; set => Set(ref rateText, value); }
    public string LimitText { get => limitText; set => Set(ref limitText, value); }
    public string CashbackText { get => cashbackText; set => Set(ref cashbackText, value); }
    public string FeeText { get => feeText; set => Set(ref feeText, value); }
    public string TermText { get => termText; set => Set(ref termText, value); }
    public string AmountText { get => amountText; set => Set(ref amountText, value); }
    public string SearchText { get => searchText; set => Set(ref searchText, value); }
    public bool Overdue { get => overdue; set => Set(ref overdue, value); }
    public DateTime? OpeningDate { get => openingDate; set => Set(ref openingDate, value); }
    public DateTime? OperationDate { get => operationDate; set => Set(ref operationDate, value); }
    public string StatusMessage { get => statusMessage; private set => Set(ref statusMessage, value); }
    public bool IsError { get => isError; private set => Set(ref isError, value); }
    public bool IsDebit => KindIndex == 0;
    public bool IsCredit => KindIndex == 1;
    public bool IsDeposit => KindIndex == 2;
    public bool CanChooseType => SelectedAccount is null;
    public string ListSummary => $"Показано рахунків: {Accounts.Count}";

    public int KindIndex
    {
        get => kindIndex;
        set
        {
            Set(ref kindIndex, value);
            Changed(nameof(IsDebit));
            Changed(nameof(IsCredit));
            Changed(nameof(IsDeposit));
        }
    }

    public Account? SelectedAccount
    {
        get => selectedAccount;
        set
        {
            Set(ref selectedAccount, value);
            Changed(nameof(CanChooseType));
            CommandManager.InvalidateRequerySuggested();
            if (value == null)
            {
                return;
            }
            Name = value.Name;
            BalanceText = value.Balance.ToString("F2");
            RateText = value.AnnualInterestRate.ToString("F2");
            switch (value)
            {
                case DebitAccount debit:
                    KindIndex = 0;
                    LimitText = debit.DailyWithdrawalLimit.ToString("F2");
                    CashbackText = debit.CashbackRate.ToString("F2");
                    break;
                case CreditAccount credit:
                    KindIndex = 1;
                    LimitText = credit.CreditLimit.ToString("F2");
                    FeeText = credit.WithdrawalFeeRate.ToString("F2");
                    Overdue = credit.HasOverdueDebt;
                    break;
                case DepositAccount deposit:
                    KindIndex = 2;
                    TermText = deposit.TermMonths.ToString();
                    OpeningDate = deposit.OpeningDate == default ? deposit.MaturityDate.AddMonths(-deposit.TermMonths) : deposit.OpeningDate;
                    break;
            }
        }
    }

    public ICommand AddCommand { get; private set; } = null!;
    public ICommand EditCommand { get; private set; } = null!;
    public ICommand DeleteCommand { get; private set; } = null!;
    public ICommand ClearCommand { get; private set; } = null!;
    public ICommand SearchCommand { get; private set; } = null!;
    public ICommand AddFundsCommand { get; private set; } = null!;
    public ICommand WithdrawCommand { get; private set; } = null!;
    public ICommand InterestCommand { get; private set; } = null!;

    public MainViewModel(IAccountService service, ILogger<MainViewModel> logger)
    {
        this.service = service;
        this.logger = logger;
        ConfigureCommands();
        Refresh();
    }

    // Кожна кнопка викликає один окремий метод.
    private void ConfigureCommands()
    {
        AddCommand = new RelayCommand(AddAccount, CanAddAccount);
        EditCommand = new RelayCommand(EditAccount, HasSelectedAccount);
        DeleteCommand = new RelayCommand(DeleteAccount, HasSelectedAccount);
        ClearCommand = new RelayCommand(Clear);
        SearchCommand = new RelayCommand(SearchAccounts);
        AddFundsCommand = new RelayCommand(AddFunds, HasSelectedAccount);
        WithdrawCommand = new RelayCommand(WithdrawFunds, HasSelectedAccount);
        InterestCommand = new RelayCommand(ShowInterest, HasSelectedAccount);
    }

    private bool HasSelectedAccount()
    {
        return SelectedAccount != null;
    }

    private bool CanAddAccount()
    {
        return SelectedAccount == null;
    }

    private void AddAccount()
    {
        Run(AddAccountAction);
    }

    private void AddAccountAction()
    {
        AccountForm form = ReadForm();
        Account account = service.Save(form);
        SearchText = "";
        Refresh(account.Id);
        Message("Рахунок додано. Для нового запису натисніть «Очистити».");
    }

    private void EditAccount()
    {
        Run(EditAccountAction);
    }

    private void EditAccountAction()
    {
        if (SelectedAccount == null)
        {
            return;
        }
        AccountForm form = ReadForm();
        Account account = service.Save(form, SelectedAccount.Id);
        SearchText = "";
        Refresh(account.Id);
        Message("Зміни збережено.");
    }

    private void DeleteAccount()
    {
        Run(DeleteAccountAction);
    }

    private void DeleteAccountAction()
    {
        if (SelectedAccount == null)
        {
            return;
        }
        service.Delete(SelectedAccount.Id);
        Clear();
        Refresh();
        Message("Рахунок видалено.");
    }

    private void SearchAccounts()
    {
        Run(SearchAccountsAction);
    }

    private void SearchAccountsAction()
    {
        Refresh();
        Message("Список оновлено.");
    }

    private void AddFunds()
    {
        Run(AddFundsAction);
    }

    private void AddFundsAction()
    {
        Transact(false);
    }

    private void WithdrawFunds()
    {
        Run(WithdrawFundsAction);
    }

    private void WithdrawFundsAction()
    {
        Transact(true);
    }

    private void ShowInterest()
    {
        Run(ShowInterestAction);
    }

    private void ShowInterestAction()
    {
        if (SelectedAccount == null)
        {
            return;
        }
        decimal interest = service.CalculateInterest(SelectedAccount.Id);
        Message($"Розраховані відсотки: {interest:F2} грн. Баланс не змінено.");
    }

    // Перетворюємо текст із полів на числа для банківських операцій.
    private AccountForm ReadForm()
    {
        decimal balance = Number(BalanceText, "Баланс");
        decimal rate = Number(RateText, "Ставка");
        decimal limit = 0m;
        decimal cashback = 0m;
        decimal fee = 0m;
        int term = 0;
        DateTime date = DateTime.Today;

        if (IsDebit || IsCredit)
        {
            limit = Number(LimitText, "Ліміт");
        }
        if (IsDebit)
        {
            cashback = Number(CashbackText, "Кешбек");
        }
        if (IsCredit)
        {
            fee = Number(FeeText, "Комісія");
        }
        if (IsDeposit)
        {
            if (!int.TryParse(TermText, out term))
            {
                throw new ArgumentException("Строк має бути цілим числом.");
            }
            if (OpeningDate == null)
            {
                throw new ArgumentException("Виберіть дату відкриття.");
            }
            date = OpeningDate.Value;
        }

        return new AccountForm(Name, (AccountKind)KindIndex, balance, rate,
            limit, cashback, fee, Overdue, term, date);
    }

    private void Transact(bool withdraw)
    {
        if (SelectedAccount == null)
        {
            return;
        }
        if (OperationDate == null)
        {
            throw new ArgumentException("Виберіть дату операції.");
        }
        int id = SelectedAccount.Id;
        decimal amount = Number(AmountText, "Сума");
        TransactionContext context = new TransactionContext(amount, OperationDate.Value);
        TransactionResult result = service.Transact(id, context, withdraw);
        Refresh(id);
        Message($"{result.Reason} Баланс: {result.BalanceAfter:F2} грн", result.Status == TransactionStatus.Rejected);
    }

    private void Refresh(int? selectId = null)
    {
        var items = service.GetAll(SearchText);
        Accounts.Clear();
        foreach (Account account in items)
        {
            Accounts.Add(account);
        }
        SelectedAccount = Accounts.FirstOrDefault(account => account.Id == selectId);
        Changed(nameof(ListSummary));
    }

    private void Clear()
    {
        SelectedAccount = null;
        Name = "";
        BalanceText = "5000";
        RateText = "5";
        LimitText = "1000";
        CashbackText = "1";
        FeeText = "2";
        TermText = "6";
        Overdue = false;
        OpeningDate = DateTime.Today;
        KindIndex = 0;
        Message("Форму очищено. Заповніть дані нового рахунку.");
    }

    private static decimal Number(string text, string field)
    {
        if (!decimal.TryParse(text.Trim().Replace(',', '.'), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out decimal value))
        {
            throw new ArgumentException($"Поле «{field}» має містити число.");
        }
        return value;
    }

    private void Run(Action action)
    {
        // Спільна обробка помилок усіх кнопок.
        try
        {
            action();
        }
        catch (Exception exception) when (exception is ArgumentException or KeyNotFoundException)
        {
            logger.LogWarning("ValidationFailed: {Reason}", exception.Message);
            Message(exception.Message, true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            logger.LogError(exception, "OperationFailed");
            Message("Зміни не збережено. Перевірте доступ до файлу даних.", true);
        }
    }

    private void Message(string text, bool error = false)
    {
        StatusMessage = text;
        IsError = error;
    }

    private void Set<T>(ref T field, T value, [CallerMemberName] string? property = null)
    {
        field = value;
        Changed(property);
    }
    // Повідомляємо вікну: значення змінилося, його треба показати заново.
    private void Changed([CallerMemberName] string? property = null)
    {
        if (PropertyChanged != null)
        {
            PropertyChanged(this, new PropertyChangedEventArgs(property));
        }
    }
    public event PropertyChangedEventHandler? PropertyChanged;
}

