namespace SiWarga.Models;

public sealed record AdminLetterRequestSummary(
    DateOnly Date,
    string ApplicantName,
    string LetterType,
    string Status,
    string StatusKey);

public sealed record AdminDashboardViewModel(
    int PendingAccountVerifications,
    int LettersInProgress,
    int Residents,
    int FamilyCards,
    IReadOnlyList<AdminLetterRequestSummary> LatestRequests);
