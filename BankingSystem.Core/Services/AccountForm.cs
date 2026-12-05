namespace BankingSystem.Services;

public enum AccountKind { Debit, Credit, Deposit }

public record AccountForm(string Name, AccountKind Kind, decimal Balance, decimal Rate,
    decimal Limit, decimal CashbackRate, decimal FeeRate, bool Overdue, int TermMonths, DateTime OpeningDate);
