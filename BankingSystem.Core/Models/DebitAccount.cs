namespace BankingSystem;

public class DebitAccount : Account, ITransactable
{
    public decimal CashbackRate { get; set; }
    public decimal DailyWithdrawalLimit { get; set; }
    public DateTime LastWithdrawalDate { get; set; }
    public decimal WithdrawnToday { get; set; }

    public DebitAccount()
    {
    }

    public DebitAccount(string name, decimal balance, decimal rate, decimal cashbackRate, decimal dailyLimit)
        : base(name, balance, rate)
    {
        CashbackRate = cashbackRate;
        DailyWithdrawalLimit = dailyLimit;
    }

    public TransactionResult Withdraw(TransactionContext context)
    {
        if (context.Amount <= 0m)
        {
            return new(TransactionStatus.Rejected, "Сума має бути додатною.", Balance);
        }
        if (context.OperationDate.Date < LastWithdrawalDate.Date)
        {
            return new(TransactionStatus.Rejected, "Операція заднім числом заборонена.", Balance);
        }
        if (context.Amount > Balance)
        {
            return new(TransactionStatus.Rejected, "Недостатньо власних коштів.", Balance);
        }
        decimal used = context.OperationDate.Date == LastWithdrawalDate.Date ? WithdrawnToday : 0m;
        if (context.Amount > DailyWithdrawalLimit - used)
        {
            return new(TransactionStatus.Rejected, "Перевищено добовий ліміт.", Balance);
        }
        Balance -= context.Amount;
        LastWithdrawalDate = context.OperationDate.Date;
        WithdrawnToday = used + context.Amount;
        return new(TransactionStatus.Success, "Кошти знято.", Balance);
    }

    public override decimal CalculateInterest()
    {
        return Balance > 0m ? Balance * AnnualInterestRate / 100m : 0m;
    }
}
