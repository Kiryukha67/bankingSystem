namespace BankingSystem.Services;

public interface IAccountService
{
    IReadOnlyList<Account> GetAll(string search = "");
    Account Save(AccountForm form, int? id = null);
    void Delete(int id);
    TransactionResult Transact(int id, TransactionContext context, bool withdraw);
    decimal CalculateInterest(int id);
}
