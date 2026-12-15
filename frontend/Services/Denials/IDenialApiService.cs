
using insureflow_portal.Models.Denials;

namespace insureflow_portal.Services.Denials;

public interface IDenialApiService
{
    // Denials
    Task<List<DenialDto>?> GetDenialsAsync(
        string? search = null,
        string? status = null,
        string? denialCategory = null,
        Guid? claimExternalId = null,
        DateTime? denialDateFrom = null,
        DateTime? denialDateTo = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<DenialDto?> GetDenialByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<DenialDto?> CreateDenialAsync(
        CreateDenialRequest request,
        CancellationToken cancellationToken = default);

    Task<DenialDto?> UpdateDenialAsync(
        Guid id,
        UpdateDenialRequest request,
        CancellationToken cancellationToken = default);

    // Assignment
    Task<DenialDto?> AssignDenialAsync(
        Guid id,
        AssignDenialRequest request,
        CancellationToken cancellationToken = default);

    Task<DenialDto?> UnassignDenialAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    // Activities
    Task<List<DenialActivityDto>?> GetActivitiesAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<DenialActivityDto?> AddActivityAsync(
        Guid id,
        DenialActivityRequest request,
        CancellationToken cancellationToken = default);

    // Attachments
    Task<List<DenialAttachmentDto>?> GetAttachmentsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<DenialAttachmentDto?> AddAttachmentAsync(
        Guid id,
        CreateDenialAttachmentRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAttachmentAsync(
        Guid id,
        Guid attachmentId,
        CancellationToken cancellationToken = default);

    // Payer responses
    Task<List<DenialPayerResponseDto>?> GetPayerResponsesAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<DenialPayerResponseDto?> AddPayerResponseAsync(
        Guid id,
        CreateDenialPayerResponseRequest request,
        CancellationToken cancellationToken = default);

    // Resolutions
    Task<List<DenialResolutionDto>?> GetResolutionsAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<DenialResolutionDto?> AddResolutionAsync(
        Guid id,
        CreateDenialResolutionRequest request,
        CancellationToken cancellationToken = default);

    // Reasons
    Task<List<DenialReasonDto>?> GetReasonsAsync(
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    Task<DenialReasonDto?> CreateReasonAsync(
        CreateDenialReasonRequest request,
        CancellationToken cancellationToken = default);

    Task<DenialReasonDto?> UpdateReasonAsync(
        Guid id,
        UpdateDenialReasonRequest request,
        CancellationToken cancellationToken = default);

    // Appeal and history
    Task<DenialDto?> AppealDenialAsync(
        Guid id,
        AppealDenialRequest request,
        CancellationToken cancellationToken = default);

    Task<List<DenialActivityDto>?> GetHistoryAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
