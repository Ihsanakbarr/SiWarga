namespace SiWarga.Models;

public sealed record AdminInventoryItem(
    int Id,
    string Name,
    int Quantity,
    string Unit,
    int AvailableQuantity);

public sealed record AdminInventoryLoan(
    int Id,
    string BorrowerName,
    int ItemId,
    string ItemName,
    int Quantity,
    DateOnly BorrowDate,
    DateOnly ReturnDate,
    string Purpose,
    string Status,
    string StatusKey);

public sealed record AdminInventoryViewModel(
    IReadOnlyList<AdminInventoryItem> Items,
    IReadOnlyList<AdminInventoryLoan> Loans);
