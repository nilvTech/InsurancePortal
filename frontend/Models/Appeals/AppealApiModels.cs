
namespace insureflow_portal.Models.Appeals;

// Requests

public sealed record CreateAppealRequestDto(
    Guid DenialExternalId,
    string AppealNumber,
    string AppealLevel,
    string AppealReason,
    string? AppealNotes,
    DateTime? AppealDeadlineUtc);

public sealed record UpdateAppealRequestDto(
    string AppealLevel,
    string AppealReason,
    string? AppealNotes,
    DateTime? AppealDeadlineUtc);

public sealed record RecordAppealDecisionRequestDto(
    string Decision,
    string? DecisionNotes);

public sealed record AppealDocumentationRequestDto(
    string DocumentTitle,
    string DocumentType,
    string? Description,
    string? StorageReference);

public sealed record AppealAttachmentRequestDto(
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string StorageReference);

public sealed record AppealExternalReviewRequestDto(
    string ReviewingOrganization,
    string? ExternalReferenceNumber,
    DateTime? ReviewDueAtUtc,
    string? ReviewNotes);

public sealed record MarkAppealNotificationsReadRequestDto(
    IReadOnlyCollection<Guid>? NotificationExternalIds);

// Documentation response

public sealed record AppealDocumentationDto(
    Guid ExternalId,
    Guid AppealExternalId,
    string DocumentTitle,
    string DocumentType,
    string? Description,
    string? StorageReference,
    DateTime CreatedAtUtc);

// Attachment response

public sealed record AppealAttachmentDto(
    long Id,
    Guid AppealExternalId,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string StorageReference,
    DateTime UploadedAtUtc,
    long? UploadedByUserId);

// External review response

public sealed record AppealExternalReviewDto(
    Guid ExternalId,
    Guid AppealExternalId,
    string ReviewingOrganization,
    string? ExternalReferenceNumber,
    string Status,
    DateTime RequestedAtUtc,
    DateTime? ReviewDueAtUtc,
    DateTime? RespondedAtUtc,
    string? ReviewNotes);

// History response

public sealed record AppealHistoryDto(
    Guid ExternalId,
    Guid AppealExternalId,
    string ActivityType,
    string Description,
    long? PerformedByUserId,
    DateTime ActivityDateUtc);

// Notification response

public sealed record AppealNotificationDto(
    Guid ExternalId,
    Guid AppealExternalId,
    string NotificationType,
    string Title,
    string Message,
    long? RecipientUserId,
    bool IsRead,
    DateTime? ReadAtUtc,
    DateTime CreatedAtUtc);
