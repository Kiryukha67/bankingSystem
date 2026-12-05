namespace BankingSystem;

public class CreditAccount : Account, ITransactable
{
    public decimal CreditLimit { get; set; }
    public decimal WithdrawalFeeRate { get; set; }
    public bool HasOverdueDebt { get; set; }

    public CreditAccount()
    {
    }

    public CreditAccount(string name, decimal balance, decimal rate, decimal limit, decimal feeRate, bool overdue)
        : base(name, balance, rate)
    {
        CreditLimit = limit;
        WithdrawalFeeRate = feeRate;
        HasOverdueDebt = overdue;
    }

    public TransactionResult Withdraw(TransactionContext context)
    {
        if (context.Amount <= 0m)
        {
            return new(TransactionStatus.Rejected, "Сума має бути додатною.", Balance);
        }
        if (HasOverdueDebt)
        {
            return new(TransactionStatus.Rejected, "Є прострочення за кредитом.", Balance);
        }
        decimal fee = decimal.Round(context.Amount * WithdrawalFeeRate / 100m, 2);
        decimal total = context.Amount + fee;
        if (Balance - total < -CreditLimit)
        {
            return new(TransactionStatus.Rejected, "Перевищено кредитний ліміт з комісією.", Balance);
        }
        Balance -= total;
        return new(TransactionStatus.Success, "Кошти та комісію списано.", Balance);
    }

    public override decimal CalculateInterest()
    {
        return Balance < 0m ? -Balance * AnnualInterestRate / 100m : 0m;
    }
}
