
using insureflow_portal.Models.Appeals;

namespace insureflow_portal.Services.Appeals;

public interface IAppealApiService
{
    Task<List<AppealDto>?> GetAppealsAsync(
        string? search = null,
        string? status = null,
        Guid? denialExternalId = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<AppealDto?> GetAppealAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default);

    Task<AppealDto?> CreateAppealAsync(
        CreateAppealRequestDto request,
        CancellationToken cancellationToken = default);

    Task<AppealDto?> UpdateAppealAsync(
        Guid appealExternalId,
        UpdateAppealRequestDto request,
        CancellationToken cancellationToken = default);

    Task<AppealDto?> SubmitAppealAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default);

    Task<AppealDto?> WithdrawAppealAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default);

    Task<AppealDto?> RecordDecisionAsync(
        Guid appealExternalId,
        RecordAppealDecisionRequestDto request,
        CancellationToken cancellationToken = default);

    Task<List<AppealDocumentationDto>?> GetDocumentationAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default);

    Task<AppealDocumentationDto?> AddDocumentationAsync(
        Guid appealExternalId,
        AppealDocumentationRequestDto request,
        CancellationToken cancellationToken = default);

    Task<List<AppealAttachmentDto>?> GetAttachmentsAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default);

    Task<AppealAttachmentDto?> AddAttachmentAsync(
        Guid appealExternalId,
        AppealAttachmentRequestDto request,
        CancellationToken cancellationToken = default);

    Task DeleteAttachmentAsync(
        Guid appealExternalId,
        long attachmentId,
        CancellationToken cancellationToken = default);

    Task<List<AppealExternalReviewDto>?> GetExternalReviewsAsync(
        string? status = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<AppealExternalReviewDto?> CreateExternalReviewAsync(
        Guid appealExternalId,
        AppealExternalReviewRequestDto request,
        CancellationToken cancellationToken = default);

    Task<List<AppealHistoryDto>?> GetHistoryAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default);

    Task<List<AppealNotificationDto>?> GetNotificationsAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default);

    Task<int?> MarkNotificationsReadAsync(
        Guid appealExternalId,
        MarkAppealNotificationsReadRequestDto request,
        CancellationToken cancellationToken = default);
}
