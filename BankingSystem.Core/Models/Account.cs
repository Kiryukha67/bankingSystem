using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace BankingSystem;

[JsonDerivedType(typeof(DebitAccount), "debit")]
[JsonDerivedType(typeof(CreditAccount), "credit")]
[JsonDerivedType(typeof(DepositAccount), "deposit")]
[XmlInclude(typeof(DebitAccount))]
[XmlInclude(typeof(CreditAccount))]
[XmlInclude(typeof(DepositAccount))]
public abstract class Account : IBankAccount
{
    private static int nextId = 1;
    private int id;

    public int Id
    {
        get { return id; }
        set
        {
            if (value <= 0 || value == int.MaxValue) { throw new ArgumentOutOfRangeException(nameof(value)); }
            id = value;
            nextId = Math.Max(nextId, value + 1);
        }
    }

    private string name = "Рахунок";
    private decimal annualInterestRate;

    // Валідовані публічні сетери сумісні зі стандартним XmlSerializer.
    public string Name
    {
        get { return name; }
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            name = value;
        }
    }
    public decimal Balance { get; set; }
    public decimal AnnualInterestRate
    {
        get { return annualInterestRate; }
        set
        {
            if (value < 0m || value > 100m) { throw new ArgumentOutOfRangeException(nameof(value), "Ставка — від 0 до 100%."); }
            annualInterestRate = value;
        }
    }

    protected Account()
    {
        Id = nextId++;
    }

    protected Account(string name, decimal balance, decimal annualInterestRate) : this()
    {
        Name = name;
        Balance = balance;
        AnnualInterestRate = annualInterestRate;
    }

    public TransactionResult AddFunds(decimal amount)
    {
        if (amount <= 0m)
        {
            return new(TransactionStatus.Rejected, "Сума має бути додатною.", Balance);
        }
        Balance += amount;
        return new(TransactionStatus.Success, "Рахунок поповнено.", Balance);
    }

    public abstract decimal CalculateInterest();
}

