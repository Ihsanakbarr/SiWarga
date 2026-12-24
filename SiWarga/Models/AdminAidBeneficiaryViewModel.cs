namespace SiWarga.Models;

public sealed record AdminAidBeneficiary(
    int Number,
    string Name,
    string AidType,
    string PublicationStatus,
    string PublicationStatusKey);

public sealed record AdminAidBeneficiaryViewModel(
    IReadOnlyList<AdminAidBeneficiary> Beneficiaries);
