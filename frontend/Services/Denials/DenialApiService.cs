
using System.Globalization;
using insureflow_portal.Models.Denials;
using insureflow_portal.Services.Api;

namespace insureflow_portal.Services.Denials;

public sealed class DenialApiService(IApiClient apiClient)
    : IDenialApiService
{
    private const string BaseEndpoint = "api/v1/denials";

    // =========================================================
    // DENIALS
    // =========================================================

    public async Task<List<DenialDto>?> GetDenialsAsync(
        string? search = null,
        string? status = null,
        string? denialCategory = null,
        Guid? claimExternalId = null,
        DateTime? denialDateFrom = null,
        DateTime? denialDateTo = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var parameters = new List<string>();

        AddParameter(parameters, "search", search);
        AddParameter(parameters, "status", status);
        AddParameter(parameters, "denialCategory", denialCategory);

        if (claimExternalId.HasValue &&
            claimExternalId.Value != Guid.Empty)
        {
            AddParameter(
                parameters,
                "claimExternalId",
                claimExternalId.Value.ToString());
        }

        if (denialDateFrom.HasValue)
        {
            AddParameter(
                parameters,
                "denialDateFrom",
                denialDateFrom.Value.ToString(
                    "O",
                    CultureInfo.InvariantCulture));
        }

        if (denialDateTo.HasValue)
        {
            AddParameter(
                parameters,
                "denialDateTo",
                denialDateTo.Value.ToString(
                    "O",
                    CultureInfo.InvariantCulture));
        }

        AddParameter(
            parameters,
            "page",
            page.ToString(CultureInfo.InvariantCulture));

        AddParameter(
            parameters,
            "pageSize",
            pageSize.ToString(CultureInfo.InvariantCulture));

        var endpoint = BuildEndpoint(BaseEndpoint, parameters);

        return await apiClient.GetAsync<List<DenialDto>>(
            endpoint,
            cancellationToken);
    }

    public async Task<DenialDto?> GetDenialByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await apiClient.GetAsync<DenialDto>(
            $"{BaseEndpoint}/{id}",
            cancellationToken);
    }

    public async Task<DenialDto?> CreateDenialAsync(
        CreateDenialRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.ClaimExternalId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid claim identifier is required.");
        }

        return await apiClient.PostAsync<CreateDenialRequest, DenialDto>(
            BaseEndpoint,
            request,
            cancellationToken);
    }

    public async Task<DenialDto?> UpdateDenialAsync(
        Guid id,
        UpdateDenialRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        ArgumentNullException.ThrowIfNull(request);

        return await apiClient.PutAsync<UpdateDenialRequest, DenialDto>(
            $"{BaseEndpoint}/{id}",
            request,
            cancellationToken);
    }

    // =========================================================
    // ASSIGNMENT
    // =========================================================

    public async Task<DenialDto?> AssignDenialAsync(
        Guid id,
        AssignDenialRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        ArgumentNullException.ThrowIfNull(request);

        if (request.UserId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request.UserId),
                "User ID must be greater than zero.");
        }

        return await apiClient.PostAsync<AssignDenialRequest, DenialDto>(
            $"{BaseEndpoint}/{id}/assign",
            request,
            cancellationToken);
    }

    public async Task<DenialDto?> UnassignDenialAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await apiClient.PostAsync<object, DenialDto>(
            $"{BaseEndpoint}/{id}/unassign",
            new { },
            cancellationToken);
    }

    // =========================================================
    // ACTIVITIES
    // =========================================================

    public async Task<List<DenialActivityDto>?> GetActivitiesAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await apiClient.GetAsync<List<DenialActivityDto>>(
            $"{BaseEndpoint}/{id}/activities",
            cancellationToken);
    }

    public async Task<DenialActivityDto?> AddActivityAsync(
        Guid id,
        DenialActivityRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        ArgumentNullException.ThrowIfNull(request);

        return await apiClient.PostAsync<
            DenialActivityRequest,
            DenialActivityDto>(
                $"{BaseEndpoint}/{id}/activities",
                request,
                cancellationToken);
    }

    // =========================================================
    // ATTACHMENTS
    // =========================================================

    public async Task<List<DenialAttachmentDto>?> GetAttachmentsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await apiClient.GetAsync<List<DenialAttachmentDto>>(
            $"{BaseEndpoint}/{id}/attachments",
            cancellationToken);
    }

    public async Task<DenialAttachmentDto?> AddAttachmentAsync(
        Guid id,
        CreateDenialAttachmentRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        ArgumentNullException.ThrowIfNull(request);

        return await apiClient.PostAsync<
            CreateDenialAttachmentRequest,
            DenialAttachmentDto>(
                $"{BaseEndpoint}/{id}/attachments",
                request,
                cancellationToken);
    }

    public async Task DeleteAttachmentAsync(
        Guid id,
        Guid attachmentId,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        EnsureValidId(attachmentId);

        await apiClient.DeleteAsync(
            $"{BaseEndpoint}/{id}/attachments/{attachmentId}",
            cancellationToken);
    }

    // =========================================================
    // PAYER RESPONSES
    // =========================================================

    public async Task<List<DenialPayerResponseDto>?> GetPayerResponsesAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await apiClient.GetAsync<List<DenialPayerResponseDto>>(
            $"{BaseEndpoint}/{id}/payer-responses",
            cancellationToken);
    }

    public async Task<DenialPayerResponseDto?> AddPayerResponseAsync(
        Guid id,
        CreateDenialPayerResponseRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        ArgumentNullException.ThrowIfNull(request);

        return await apiClient.PostAsync<
            CreateDenialPayerResponseRequest,
            DenialPayerResponseDto>(
                $"{BaseEndpoint}/{id}/payer-responses",
                request,
                cancellationToken);
    }

    // =========================================================
    // RESOLUTIONS
    // =========================================================

    public async Task<List<DenialResolutionDto>?> GetResolutionsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await apiClient.GetAsync<List<DenialResolutionDto>>(
            $"{BaseEndpoint}/{id}/resolutions",
            cancellationToken);
    }

    public async Task<DenialResolutionDto?> AddResolutionAsync(
        Guid id,
        CreateDenialResolutionRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        ArgumentNullException.ThrowIfNull(request);

        return await apiClient.PostAsync<
            CreateDenialResolutionRequest,
            DenialResolutionDto>(
                $"{BaseEndpoint}/{id}/resolutions",
                request,
                cancellationToken);
    }

    // =========================================================
    // DENIAL REASONS
    // =========================================================

    public async Task<List<DenialReasonDto>?> GetReasonsAsync(
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = new List<string>();

        if (isActive.HasValue)
        {
            AddParameter(
                parameters,
                "isActive",
                isActive.Value ? "true" : "false");
        }

        var endpoint = BuildEndpoint(
            $"{BaseEndpoint}/reasons",
            parameters);

        return await apiClient.GetAsync<List<DenialReasonDto>>(
            endpoint,
            cancellationToken);
    }

    public async Task<DenialReasonDto?> CreateReasonAsync(
        CreateDenialReasonRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return await apiClient.PostAsync<
            CreateDenialReasonRequest,
            DenialReasonDto>(
                $"{BaseEndpoint}/reasons",
                request,
                cancellationToken);
    }

    public async Task<DenialReasonDto?> UpdateReasonAsync(
        Guid id,
        UpdateDenialReasonRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        ArgumentNullException.ThrowIfNull(request);

        return await apiClient.PutAsync<
            UpdateDenialReasonRequest,
            DenialReasonDto>(
                $"{BaseEndpoint}/reasons/{id}",
                request,
                cancellationToken);
    }

    // =========================================================
    // APPEALS
    // =========================================================

    public async Task<DenialDto?> AppealDenialAsync(
        Guid id,
        AppealDenialRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        ArgumentNullException.ThrowIfNull(request);

        return await apiClient.PostAsync<AppealDenialRequest, DenialDto>(
            $"{BaseEndpoint}/{id}/appeal",
            request,
            cancellationToken);
    }

    // =========================================================
    // HISTORY
    // =========================================================

    public async Task<List<DenialActivityDto>?> GetHistoryAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await apiClient.GetAsync<List<DenialActivityDto>>(
            $"{BaseEndpoint}/{id}/history",
            cancellationToken);
    }

    // =========================================================
    // PRIVATE HELPERS
    // =========================================================

    private static string BuildEndpoint(
        string baseEndpoint,
        IReadOnlyCollection<string> parameters)
    {
        return parameters.Count == 0
            ? baseEndpoint
            : $"{baseEndpoint}?{string.Join("&", parameters)}";
    }

    private static void AddParameter(
        ICollection<string> parameters,
        string name,
        string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        parameters.Add(
            $"{Uri.EscapeDataString(name)}=" +
            $"{Uri.EscapeDataString(value.Trim())}");
    }

    private static void EnsureValidId(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid denial identifier is required.",
                nameof(id));
        }
    }
}
