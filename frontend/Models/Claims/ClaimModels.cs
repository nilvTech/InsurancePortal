namespace insureflow_portal.Models.Claims;

public sealed class ClaimPagedResponse
{
    public List<ClaimDto> Value { get; set; } = [];
    public int Count { get; set; }
}

public sealed class ClaimStatusPagedResponse
{
    public List<ClaimStatusDto> Value { get; set; } = [];
    public int Count { get; set; }
}

public sealed record ClaimDto(
    Guid Id,
    long TenantId,
    Guid PatientId,
    Guid PatientInsuranceId,
    Guid PayerId,
    Guid ProviderId,
    string ClaimNumber,
    string ClaimType,
    string Status,
    DateTime ServiceFrom,
    DateTime ServiceTo,
    decimal TotalChargeAmount,
    string? PayerClaimNumber,
    string? SubmissionReference,
    DateTime? SubmittedAtUtc,
    DateTime? LastStatusCheckedAtUtc,
    string? Notes,
    IReadOnlyList<ClaimLineDto> Lines,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record ClaimLineDto(
    Guid Id,
    int LineNumber,
    string ProcedureCode,
    string? Modifier1,
    string? Modifier2,
    string? Modifier3,
    string? Modifier4,
    string? PlaceOfService,
    decimal Units,
    decimal ChargeAmount,
    DateTime ServiceDate,
    string? DiagnosisPointers);

public sealed record ClaimLineInput(
    int LineNumber,
    string ProcedureCode,
    decimal Units,
    decimal ChargeAmount,
    DateTime ServiceDate,
    string? Modifier1 = null,
    string? Modifier2 = null,
    string? Modifier3 = null,
    string? Modifier4 = null,
    string? PlaceOfService = null,
    string? DiagnosisPointers = null);

public sealed record CreateClaimRequest(
    Guid PatientId,
    Guid PatientInsuranceId,
    Guid PayerId,
    Guid ProviderId,
    string ClaimNumber,
    string ClaimType,
    DateTime ServiceFrom,
    DateTime ServiceTo,
    string? Notes = null,
    IReadOnlyList<ClaimLineInput>? Lines = null);

public sealed record UpdateClaimRequest(
    Guid PatientId,
    Guid PatientInsuranceId,
    Guid PayerId,
    Guid ProviderId,
    string ClaimType,
    DateTime ServiceFrom,
    DateTime ServiceTo,
    string? Notes = null,
    IReadOnlyList<ClaimLineInput>? Lines = null);

public sealed record ClaimValidationDto(
    Guid ClaimId,
    bool IsValid,
    IReadOnlyList<string> Errors,
    IReadOnlyList<string> Warnings,
    decimal CalculatedTotalChargeAmount,
    DateTime ValidatedAtUtc);

public sealed record ClaimHistoryDto(
    long Id,
    string FromStatus,
    string ToStatus,
    string? Note,
    DateTime ChangedAt,
    long? ChangedByUserId);

public sealed record ClaimRejectionDto(
    long Id,
    Guid ClaimId,
    string RejectionCode,
    string RejectionMessage,
    string? Source,
    string? ExternalReference,
    DateTime RejectedAt);

public sealed record ClaimSubmissionResponseDto(
    Guid ClaimId,
    string ClaimStatus,
    string? PayerClaimNumber,
    string? SubmissionReference,
    DateTime? SubmittedAtUtc,
    DateTime? LastStatusCheckedAtUtc);

public sealed record ClaimStatusDto(
    Guid ClaimId,
    string ClaimNumber,
    string Status,
    string? PayerClaimNumber,
    string? SubmissionReference,
    DateTime? SubmittedAtUtc,
    DateTime? LastStatusCheckedAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record ClaimStatusHistoryDto(
    long Id,
    string FromStatus,
    string ToStatus,
    string? Note,
    DateTime ChangedAtUtc,
    long? ChangedByUserId);

public sealed record ClaimDiagnosisInput(
    string Icd10Code,
    string? Description,
    int Sequence);

public sealed record ClaimDiagnosisDto(
    long Id,
    string Icd10Code,
    string? Description,
    int Sequence);

public sealed record ClaimAttachmentInput(
    string FileName,
    string StorageKey,
    string? ContentType,
    long? FileSize,
    string? DocumentType);

public sealed record ClaimAttachmentDto(
    long Id,
    string FileName,
    string? ContentType,
    long? FileSize,
    string DocumentType,
    DateTime UploadedAt);

public sealed record RejectClaimRequest(
string RejectionCode,
string RejectionMessage,
string? Source = null);