namespace SiWarga.Models;

public sealed record ResidentInventoryItem(
    int Id,
    string Name,
    int Quantity,
    string Unit,
    int AvailableQuantity,
    string Status,
    string StatusKey);

public sealed record ResidentInventoryViewModel(
    IReadOnlyList<ResidentInventoryItem> Items,
    int SelectedItemId);
