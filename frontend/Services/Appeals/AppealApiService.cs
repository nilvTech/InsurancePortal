
using System.Globalization;
using insureflow_portal.Models.Appeals;
using insureflow_portal.Services.Api;

namespace insureflow_portal.Services.Appeals;

public sealed class AppealApiService(IApiClient apiClient)
    : IAppealApiService
{
    private const string BaseEndpoint = "api/v1/appeals";

    public async Task<List<AppealDto>?> GetAppealsAsync(
        string? search = null,
        string? status = null,
        Guid? denialExternalId = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var parameters = new List<string>();

        AddParameter(parameters, "search", search);
        AddParameter(parameters, "status", status);

        if (denialExternalId.HasValue &&
            denialExternalId.Value != Guid.Empty)
        {
            AddParameter(
                parameters,
                "denialExternalId",
                denialExternalId.Value.ToString());
        }

        AddPaging(parameters, page, pageSize);

        return await apiClient.GetAsync<List<AppealDto>>(
            BuildEndpoint(BaseEndpoint, parameters),
            cancellationToken);
    }

    public Task<AppealDto?> GetAppealAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<AppealDto>(
            AppealEndpoint(appealExternalId),
            cancellationToken);
    }

    public Task<AppealDto?> CreateAppealAsync(
        CreateAppealRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return apiClient.PostAsync<CreateAppealRequestDto, AppealDto>(
            BaseEndpoint,
            request,
            cancellationToken);
    }

    public Task<AppealDto?> UpdateAppealAsync(
        Guid appealExternalId,
        UpdateAppealRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return apiClient.PutAsync<UpdateAppealRequestDto, AppealDto>(
            AppealEndpoint(appealExternalId),
            request,
            cancellationToken);
    }

    public Task<AppealDto?> SubmitAppealAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default)
    {
        return apiClient.PostAsync<object, AppealDto>(
            $"{AppealEndpoint(appealExternalId)}/submit",
            new { },
            cancellationToken);
    }

    public Task<AppealDto?> WithdrawAppealAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default)
    {
        return apiClient.PostAsync<object, AppealDto>(
            $"{AppealEndpoint(appealExternalId)}/withdraw",
            new { },
            cancellationToken);
    }

    public Task<AppealDto?> RecordDecisionAsync(
        Guid appealExternalId,
        RecordAppealDecisionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return apiClient.PostAsync<
            RecordAppealDecisionRequestDto,
            AppealDto>(
            $"{AppealEndpoint(appealExternalId)}/decision",
            request,
            cancellationToken);
    }

    public Task<List<AppealDocumentationDto>?> GetDocumentationAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<List<AppealDocumentationDto>>(
            $"{AppealEndpoint(appealExternalId)}/documentation",
            cancellationToken);
    }

    public Task<AppealDocumentationDto?> AddDocumentationAsync(
        Guid appealExternalId,
        AppealDocumentationRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return apiClient.PostAsync<
            AppealDocumentationRequestDto,
            AppealDocumentationDto>(
            $"{AppealEndpoint(appealExternalId)}/documentation",
            request,
            cancellationToken);
    }

    public Task<List<AppealAttachmentDto>?> GetAttachmentsAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<List<AppealAttachmentDto>>(
            $"{AppealEndpoint(appealExternalId)}/attachments",
            cancellationToken);
    }

    public Task<AppealAttachmentDto?> AddAttachmentAsync(
        Guid appealExternalId,
        AppealAttachmentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return apiClient.PostAsync<
            AppealAttachmentRequestDto,
            AppealAttachmentDto>(
            $"{AppealEndpoint(appealExternalId)}/attachments",
            request,
            cancellationToken);
    }

    public Task DeleteAttachmentAsync(
        Guid appealExternalId,
        long attachmentId,
        CancellationToken cancellationToken = default)
    {
        if (attachmentId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(attachmentId));
        }

        return apiClient.DeleteAsync(
            $"{AppealEndpoint(appealExternalId)}/attachments/{attachmentId}",
            cancellationToken);
    }

    public async Task<List<AppealExternalReviewDto>?>
        GetExternalReviewsAsync(
            string? status = null,
            int page = 1,
            int pageSize = 20,
            CancellationToken cancellationToken = default)
    {
        var parameters = new List<string>();

        AddParameter(parameters, "status", status);
        AddPaging(parameters, page, pageSize);

        return await apiClient.GetAsync<List<AppealExternalReviewDto>>(
            BuildEndpoint(
                $"{BaseEndpoint}/external-review",
                parameters),
            cancellationToken);
    }

    public Task<AppealExternalReviewDto?> CreateExternalReviewAsync(
        Guid appealExternalId,
        AppealExternalReviewRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return apiClient.PostAsync<
            AppealExternalReviewRequestDto,
            AppealExternalReviewDto>(
            $"{AppealEndpoint(appealExternalId)}/external-review",
            request,
            cancellationToken);
    }

    public Task<List<AppealHistoryDto>?> GetHistoryAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<List<AppealHistoryDto>>(
            $"{AppealEndpoint(appealExternalId)}/history",
            cancellationToken);
    }

    public Task<List<AppealNotificationDto>?> GetNotificationsAsync(
        Guid appealExternalId,
        CancellationToken cancellationToken = default)
    {
        return apiClient.GetAsync<List<AppealNotificationDto>>(
            $"{AppealEndpoint(appealExternalId)}/notifications",
            cancellationToken);
    }

    public async Task<int?> MarkNotificationsReadAsync(
        Guid appealExternalId,
        MarkAppealNotificationsReadRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return await apiClient.PostAsync<
            MarkAppealNotificationsReadRequestDto,
            int>(
            $"{AppealEndpoint(appealExternalId)}/notifications/read",
            request,
            cancellationToken);
    }

    private static string AppealEndpoint(Guid appealExternalId)
    {
        if (appealExternalId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid appeal ID is required.",
                nameof(appealExternalId));
        }

        return $"{BaseEndpoint}/{appealExternalId:D}";
    }

    private static void AddPaging(
        ICollection<string> parameters,
        int page,
        int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        AddParameter(
            parameters,
            "page",
            page.ToString(CultureInfo.InvariantCulture));

        AddParameter(
            parameters,
            "pageSize",
            pageSize.ToString(CultureInfo.InvariantCulture));
    }

    private static void AddParameter(
        ICollection<string> parameters,
        string name,
        string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        parameters.Add(
            $"{Uri.EscapeDataString(name)}=" +
            $"{Uri.EscapeDataString(value.Trim())}");
    }

    private static string BuildEndpoint(
        string endpoint,
        IReadOnlyCollection<string> parameters)
    {
        return parameters.Count == 0
            ? endpoint
            : $"{endpoint}?{string.Join("&", parameters)}";
    }
}
