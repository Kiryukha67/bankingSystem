namespace BankingSystem;

public record TransactionResult(
    TransactionStatus Status,
    string Reason,
    decimal BalanceAfter);
