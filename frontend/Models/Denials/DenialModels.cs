
namespace insureflow_portal.Models.Denials;

// =========================================================
// DENIAL
// =========================================================

public sealed record DenialDto(
    Guid ExternalId,
    Guid ClaimExternalId,
    string DenialNumber,
    string DenialCode,
    string DenialReason,
    string DenialCategory,
    decimal DeniedAmount,
    DateTime DenialDate,
    DateTime? AppealDeadline,
    string Status,
    long? AssignedToUserId,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record CreateDenialRequest(
    Guid ClaimExternalId,
    string DenialNumber,
    string DenialCode,
    string DenialReason,
    string DenialCategory,
    decimal DeniedAmount,
    DateTime DenialDate,
    DateTime? AppealDeadline);

public sealed record UpdateDenialRequest(
    string DenialCode,
    string DenialReason,
    string DenialCategory,
    decimal DeniedAmount,
    DateTime DenialDate,
    DateTime? AppealDeadline);

// =========================================================
// ASSIGNMENT
// =========================================================

public sealed record AssignDenialRequest(long UserId);

// =========================================================
// ACTIVITIES AND HISTORY
// =========================================================

public sealed record DenialActivityRequest(
    string ActivityType,
    string Description);

public sealed record DenialActivityDto(
    Guid ExternalId,
    string ActivityType,
    string Description,
    long? PerformedByUserId,
    DateTime ActivityDateUtc,
    DateTime CreatedAtUtc);

// =========================================================
// ATTACHMENTS
// The API stores attachment metadata and a storage reference.
// It does not upload file bytes.
// =========================================================

public sealed record CreateDenialAttachmentRequest(
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string StorageReference);

public sealed record DenialAttachmentDto(
    Guid ExternalId,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string StorageReference,
    long? UploadedByUserId,
    DateTime UploadedAtUtc,
    DateTime CreatedAtUtc);

// =========================================================
// PAYER RESPONSES
// =========================================================

public sealed record CreateDenialPayerResponseRequest(
    string ResponseType,
    string? ResponseCode,
    string ResponseMessage,
    string? PayerReferenceNumber,
    DateTime ResponseDateUtc);

public sealed record DenialPayerResponseDto(
    Guid ExternalId,
    string ResponseType,
    string? ResponseCode,
    string ResponseMessage,
    string? PayerReferenceNumber,
    DateTime ResponseDateUtc,
    long? ReceivedByUserId,
    DateTime CreatedAtUtc);

// =========================================================
// RESOLUTIONS
// =========================================================

public sealed record CreateDenialResolutionRequest(
    string ResolutionType,
    string ResolutionNotes,
    decimal ResolvedAmount,
    DateTime ResolutionDateUtc);

public sealed record DenialResolutionDto(
    long Id,
    string ResolutionType,
    string ResolutionNotes,
    decimal ResolvedAmount,
    DateTime ResolutionDateUtc,
    long? ResolvedByUserId);

// =========================================================
// DENIAL REASONS
// =========================================================

public sealed record CreateDenialReasonRequest(
    string ReasonCode,
    string ReasonName,
    string? Description,
    string Category);

public sealed record UpdateDenialReasonRequest(
    string ReasonName,
    string? Description,
    string Category,
    bool IsActive);

public sealed record DenialReasonDto(
    Guid ExternalId,
    string ReasonCode,
    string ReasonName,
    string? Description,
    string Category,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

// =========================================================
// APPEAL
// =========================================================

public sealed record AppealDenialRequest(string? AppealNotes);
