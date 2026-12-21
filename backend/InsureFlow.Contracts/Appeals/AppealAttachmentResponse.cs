
namespace InsureFlow.Contracts.Appeals;

public sealed record AppealAttachmentResponse(
    long Id,
    Guid AppealExternalId,
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string StorageReference,
    DateTime UploadedAtUtc,
    long? UploadedByUserId);
