namespace SiWarga.Models;

public sealed record LetterRequestHistoryItem(
    int Id,
    string SubmittedDate,
    string Type,
    string Status,
    string StatusKey,
    string SubmittedTime,
    string ReviewMessage,
    int ProgressStep,
    string Detail);

public sealed record LetterRequestHistoryViewModel(
    IReadOnlyList<LetterRequestHistoryItem> Requests,
    int SelectedRequestId);

public sealed record LetterRequestRequiredDocument(
    string Name,
    string Size,
    string Status,
    string StatusKey);

public sealed record LetterRequestStatusEvent(
    string Timestamp,
    string Description,
    string StatusKey);

public sealed record LetterRequestDetailViewModel(
    LetterRequestHistoryItem Request,
    string ApplicationNumber,
    string AdminNote,
    IReadOnlyList<LetterRequestRequiredDocument> Documents,
    IReadOnlyList<LetterRequestStatusEvent> StatusEvents);
