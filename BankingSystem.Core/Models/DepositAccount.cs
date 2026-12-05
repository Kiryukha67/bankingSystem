namespace BankingSystem;

public class DepositAccount : Account, ITransactable
{
    public int TermMonths { get; set; }
    public DateTime OpeningDate { get; set; }
    public DateTime MaturityDate { get; set; }

    public DepositAccount()
    {
    }

    public DepositAccount(string name, decimal balance, decimal rate, int termMonths, DateTime openingDate)
        : base(name, balance, rate)
    {
        OpeningDate = openingDate.Date;
        TermMonths = termMonths;
        MaturityDate = openingDate.Date.AddMonths(termMonths);
    }

    public TransactionResult Withdraw(TransactionContext context)
    {
        if (context.Amount <= 0m)
        {
            return new(TransactionStatus.Rejected, "Сума має бути додатною.", Balance);
        }
        if (context.OperationDate.Date < MaturityDate.Date)
        {
            return new(TransactionStatus.Rejected, "Строк депозиту ще не завершено.", Balance);
        }
        if (context.Amount > Balance)
        {
            return new(TransactionStatus.Rejected, "Недостатньо коштів.", Balance);
        }
        Balance -= context.Amount;
        return new(TransactionStatus.Success, "Кошти знято після завершення строку.", Balance);
    }

    public override decimal CalculateInterest()
    {
        return Balance * AnnualInterestRate / 100m * TermMonths / 12m;
    }
}

