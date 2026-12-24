namespace SiWarga.Models;

public sealed record ResidentCashTransaction(
    DateOnly Date,
    string Description,
    string Type,
    string TypeKey,
    decimal Amount);

public sealed record ResidentCashSummaryViewModel(
    string SelectedMonth,
    string VerificationLabel,
    decimal OpeningBalance,
    decimal Income,
    decimal Expense,
    decimal ClosingBalance,
    IReadOnlyList<ResidentCashTransaction> Transactions);
