
using insureflow_portal.Models.Claims;

namespace insureflow_portal.Services.Claims;

public interface IClaimApiService
{
    // Claims
    Task<ClaimPagedResponse?> GetClaimsAsync(
        string? search = null,
        string? status = null,
        string? claimType = null,
        Guid? patientId = null,
        Guid? payerId = null,
        DateTime? serviceFrom = null,
        DateTime? serviceTo = null,
        int page = 1,
        int pageSize = 25,
        CancellationToken cancellationToken = default);

    Task<ClaimDto?> GetClaimByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ClaimDto?> CreateClaimAsync(
        CreateClaimRequest request,
        CancellationToken cancellationToken = default);

    Task<ClaimDto?> UpdateClaimAsync(
        Guid id,
        UpdateClaimRequest request,
        CancellationToken cancellationToken = default);

    // Validation
    Task<ClaimValidationDto?> ValidateClaimAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ClaimValidationDto?> GetValidationAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    // Submission
    Task<ClaimDto?> SubmitClaimAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ClaimDto?> ResubmitClaimAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ClaimDto?> RejectAsync(
        Guid id,
        RejectClaimRequest request,
        CancellationToken cancellationToken = default);

    // Rejections and payer response
    Task<List<ClaimRejectionDto>?> GetRejectionsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ClaimSubmissionResponseDto?> GetSubmissionResponseAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    // Claim history
    Task<List<ClaimHistoryDto>?> GetHistoryAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    // Claim lines
    Task<List<ClaimLineDto>?> GetLinesAsync(
        Guid claimId,
        CancellationToken cancellationToken = default);

    Task<ClaimLineDto?> AddLineAsync(
        Guid claimId,
        ClaimLineInput request,
        CancellationToken cancellationToken = default);

    Task<ClaimLineDto?> UpdateLineAsync(
        Guid claimId,
        Guid lineId,
        ClaimLineInput request,
        CancellationToken cancellationToken = default);

    Task DeleteLineAsync(
        Guid claimId,
        Guid lineId,
        CancellationToken cancellationToken = default);

    // Diagnoses
    Task<List<ClaimDiagnosisDto>?> GetDiagnosesAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ClaimDiagnosisDto?> AddDiagnosisAsync(
        Guid id,
        ClaimDiagnosisInput request,
        CancellationToken cancellationToken = default);

    Task DeleteDiagnosisAsync(
        Guid id,
        long diagnosisId,
        CancellationToken cancellationToken = default);

    // Attachments
    Task<List<ClaimAttachmentDto>?> GetAttachmentsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ClaimAttachmentDto?> AddAttachmentAsync(
        Guid id,
        ClaimAttachmentInput request,
        CancellationToken cancellationToken = default);

    Task DeleteAttachmentAsync(
        Guid id,
        long attachmentId,
        CancellationToken cancellationToken = default);

    // Claim statuses
    Task<ClaimStatusPagedResponse?> GetStatusesAsync(
        string? search = null,
        string? status = null,
        string? claimType = null,
        Guid? patientId = null,
        Guid? payerId = null,
        DateTime? serviceFrom = null,
        DateTime? serviceTo = null,
        int page = 1,
        int pageSize = 25,
        CancellationToken cancellationToken = default);

    Task<ClaimStatusDto?> GetStatusAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<List<ClaimStatusHistoryDto>?> GetStatusHistoryAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ClaimStatusDto?> GetCurrentStatusAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
