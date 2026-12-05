namespace BankingSystem;

public interface ITransactable
{
    TransactionResult Withdraw(TransactionContext context);
}
