namespace SiWarga.Models;

public sealed record AidDistributionSchedule(
    DateOnly Date,
    string Program,
    string Location,
    string Status,
    string StatusKey);

public sealed record ResidentNeighborhoodSummary(
    string Name,
    int FamilyCards,
    int Residents);

public sealed record ResidentAidDashboardViewModel(
    string SelectedMonth,
    IReadOnlyList<AidDistributionSchedule> Schedules,
    int FamilyCards,
    int Residents,
    int Seniors,
    IReadOnlyList<ResidentNeighborhoodSummary> Neighborhoods);
