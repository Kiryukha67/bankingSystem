namespace BankingSystem;

public interface IBankAccount : IEntity
{
    string Name { get; set; }
    decimal Balance { get; }
    decimal CalculateInterest();
}
