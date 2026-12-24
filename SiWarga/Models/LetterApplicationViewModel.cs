namespace SiWarga.Models;

public sealed record LetterApplicationDocument(
    string Key,
    string Name,
    bool IsRequired);

public sealed record LetterApplicationViewModel(
    string SelectedLetterType,
    string ResidentName,
    DateOnly SubmissionDate,
    IReadOnlyList<LetterApplicationDocument> Documents);
