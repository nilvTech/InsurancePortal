
using System.Globalization;
using insureflow_portal.Models.Claims;
using insureflow_portal.Services.Api;

namespace insureflow_portal.Services.Claims;

public sealed class ClaimApiService : IClaimApiService
{
    private const string BaseEndpoint = "api/v1/claims";

    private readonly IApiClient _apiClient;

    public ClaimApiService(IApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    // =========================================================
    // CLAIMS
    // =========================================================

    public async Task<ClaimPagedResponse?> GetClaimsAsync(
        string? search = null,
        string? status = null,
        string? claimType = null,
        Guid? patientId = null,
        Guid? payerId = null,
        DateTime? serviceFrom = null,
        DateTime? serviceTo = null,
        int page = 1,
        int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        var endpoint = BuildListEndpoint(
            BaseEndpoint,
            search,
            status,
            claimType,
            patientId,
            payerId,
            serviceFrom,
            serviceTo,
            page,
            pageSize);

        var claims = await _apiClient.GetAsync<List<ClaimDto>>(
            endpoint,
            cancellationToken);

        var result = claims ?? [];

        return new ClaimPagedResponse
        {
            Value = result,
            Count = result.Count
        };
    }

    public async Task<ClaimDto?> GetClaimByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await _apiClient.GetAsync<ClaimDto>(
            $"{BaseEndpoint}/{id}",
            cancellationToken);
    }

    public async Task<ClaimDto?> CreateClaimAsync(
        CreateClaimRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return await _apiClient.PostAsync<CreateClaimRequest, ClaimDto>(
            BaseEndpoint,
            request,
            cancellationToken);
    }

    public async Task<ClaimDto?> UpdateClaimAsync(
        Guid id,
        UpdateClaimRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        ArgumentNullException.ThrowIfNull(request);

        return await _apiClient.PutAsync<UpdateClaimRequest, ClaimDto>(
            $"{BaseEndpoint}/{id}",
            request,
            cancellationToken);
    }

    // =========================================================
    // CLAIM VALIDATION
    // =========================================================

    public async Task<ClaimValidationDto?> ValidateClaimAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await _apiClient.PostAsync<object, ClaimValidationDto>(
            $"{BaseEndpoint}/{id}/validate",
            new { },
            cancellationToken);
    }

    public async Task<ClaimValidationDto?> GetValidationAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await _apiClient.GetAsync<ClaimValidationDto>(
            $"{BaseEndpoint}/{id}/validation",
            cancellationToken);
    }

    // =========================================================
    // CLAIM SUBMISSION
    // =========================================================

    public async Task<ClaimDto?> SubmitClaimAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await _apiClient.PostAsync<object, ClaimDto>(
            $"{BaseEndpoint}/{id}/submit",
            new { },
            cancellationToken);
    }

    public async Task<ClaimDto?> ResubmitClaimAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await _apiClient.PostAsync<object, ClaimDto>(
            $"{BaseEndpoint}/{id}/resubmit",
            new { },
            cancellationToken);
    }

    // =========================================================
    // CLAIM REJECTION
    // =========================================================

    public async Task<ClaimDto?> RejectAsync(
        Guid id,
        RejectClaimRequest request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        ArgumentNullException.ThrowIfNull(request);

        return await _apiClient.PostAsync<RejectClaimRequest, ClaimDto>(
            $"{BaseEndpoint}/{id}/reject",
            request,
            cancellationToken);
    }

    // =========================================================
    // REJECTIONS AND SUBMISSION RESPONSE
    // =========================================================

    public async Task<List<ClaimRejectionDto>?> GetRejectionsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await _apiClient.GetAsync<List<ClaimRejectionDto>>(
            $"{BaseEndpoint}/{id}/rejections",
            cancellationToken);
    }

    public async Task<ClaimSubmissionResponseDto?> GetSubmissionResponseAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await _apiClient.GetAsync<ClaimSubmissionResponseDto>(
            $"{BaseEndpoint}/{id}/response",
            cancellationToken);
    }

    // =========================================================
    // CLAIM HISTORY
    // =========================================================

    public async Task<List<ClaimHistoryDto>?> GetHistoryAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await _apiClient.GetAsync<List<ClaimHistoryDto>>(
            $"{BaseEndpoint}/{id}/history",
            cancellationToken);
    }

    // =========================================================
    // CLAIM LINES
    // =========================================================

    public async Task<List<ClaimLineDto>?> GetLinesAsync(
        Guid claimId,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(claimId);

        return await _apiClient.GetAsync<List<ClaimLineDto>>(
            $"{BaseEndpoint}/{claimId}/lines",
            cancellationToken);
    }

    public async Task<ClaimLineDto?> AddLineAsync(
        Guid claimId,
        ClaimLineInput request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(claimId);
        ArgumentNullException.ThrowIfNull(request);

        return await _apiClient.PostAsync<ClaimLineInput, ClaimLineDto>(
            $"{BaseEndpoint}/{claimId}/lines",
            request,
            cancellationToken);
    }

    public async Task<ClaimLineDto?> UpdateLineAsync(
        Guid claimId,
        Guid lineId,
        ClaimLineInput request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(claimId);
        EnsureValidId(lineId);
        ArgumentNullException.ThrowIfNull(request);

        return await _apiClient.PutAsync<ClaimLineInput, ClaimLineDto>(
            $"{BaseEndpoint}/{claimId}/lines/{lineId}",
            request,
            cancellationToken);
    }

    public async Task DeleteLineAsync(
        Guid claimId,
        Guid lineId,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(claimId);
        EnsureValidId(lineId);

        await _apiClient.DeleteAsync(
            $"{BaseEndpoint}/{claimId}/lines/{lineId}",
            cancellationToken);
    }

    // =========================================================
    // CLAIM DIAGNOSES
    // =========================================================

    public async Task<List<ClaimDiagnosisDto>?> GetDiagnosesAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await _apiClient.GetAsync<List<ClaimDiagnosisDto>>(
            $"{BaseEndpoint}/{id}/diagnoses",
            cancellationToken);
    }

    public async Task<ClaimDiagnosisDto?> AddDiagnosisAsync(
        Guid id,
        ClaimDiagnosisInput request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        ArgumentNullException.ThrowIfNull(request);

        return await _apiClient.PostAsync<ClaimDiagnosisInput, ClaimDiagnosisDto>(
            $"{BaseEndpoint}/{id}/diagnoses",
            request,
            cancellationToken);
    }

    public async Task DeleteDiagnosisAsync(
        Guid id,
        long diagnosisId,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        if (diagnosisId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(diagnosisId));
        }

        await _apiClient.DeleteAsync(
            $"{BaseEndpoint}/{id}/diagnoses/{diagnosisId}",
            cancellationToken);
    }

    // =========================================================
    // CLAIM ATTACHMENTS
    // =========================================================

    public async Task<List<ClaimAttachmentDto>?> GetAttachmentsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await _apiClient.GetAsync<List<ClaimAttachmentDto>>(
            $"{BaseEndpoint}/{id}/attachments",
            cancellationToken);
    }

    public async Task<ClaimAttachmentDto?> AddAttachmentAsync(
        Guid id,
        ClaimAttachmentInput request,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);
        ArgumentNullException.ThrowIfNull(request);

        return await _apiClient.PostAsync<ClaimAttachmentInput, ClaimAttachmentDto>(
            $"{BaseEndpoint}/{id}/attachments",
            request,
            cancellationToken);
    }

    public async Task DeleteAttachmentAsync(
        Guid id,
        long attachmentId,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        if (attachmentId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(attachmentId));
        }

        await _apiClient.DeleteAsync(
            $"{BaseEndpoint}/{id}/attachments/{attachmentId}",
            cancellationToken);
    }

    // =========================================================
    // CLAIM STATUS LIST
    // =========================================================

    public async Task<ClaimStatusPagedResponse?> GetStatusesAsync(
        string? search = null,
        string? status = null,
        string? claimType = null,
        Guid? patientId = null,
        Guid? payerId = null,
        DateTime? serviceFrom = null,
        DateTime? serviceTo = null,
        int page = 1,
        int pageSize = 25,
        CancellationToken cancellationToken = default)
    {
        var endpoint = BuildListEndpoint(
            $"{BaseEndpoint}/status",
            search,
            status,
            claimType,
            patientId,
            payerId,
            serviceFrom,
            serviceTo,
            page,
            pageSize);

        return await _apiClient.GetAsync<ClaimStatusPagedResponse>(
            endpoint,
            cancellationToken);
    }

    // =========================================================
    // INDIVIDUAL CLAIM STATUS
    // =========================================================

    public async Task<ClaimStatusDto?> GetStatusAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await _apiClient.GetAsync<ClaimStatusDto>(
            $"{BaseEndpoint}/{id}/status",
            cancellationToken);
    }

    public async Task<List<ClaimStatusHistoryDto>?> GetStatusHistoryAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await _apiClient.GetAsync<List<ClaimStatusHistoryDto>>(
            $"{BaseEndpoint}/{id}/status-history",
            cancellationToken);
    }

    public async Task<ClaimStatusDto?> GetCurrentStatusAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureValidId(id);

        return await _apiClient.GetAsync<ClaimStatusDto>(
            $"{BaseEndpoint}/{id}/current-status",
            cancellationToken);
    }

    // =========================================================
    // PRIVATE HELPERS
    // =========================================================

    private static string BuildListEndpoint(
        string baseEndpoint,
        string? search,
        string? status,
        string? claimType,
        Guid? patientId,
        Guid? payerId,
        DateTime? serviceFrom,
        DateTime? serviceTo,
        int page,
        int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var parameters = new List<string>();

        AddParameter(parameters, "search", search);
        AddParameter(parameters, "status", status);
        AddParameter(parameters, "claimType", claimType);

        if (patientId.HasValue && patientId.Value != Guid.Empty)
        {
            AddParameter(parameters, "patientId", patientId.Value.ToString());
        }

        if (payerId.HasValue && payerId.Value != Guid.Empty)
        {
            AddParameter(parameters, "payerId", payerId.Value.ToString());
        }

        if (serviceFrom.HasValue)
        {
            AddParameter(
                parameters,
                "serviceFrom",
                serviceFrom.Value.ToString("O", CultureInfo.InvariantCulture));
        }

        if (serviceTo.HasValue)
        {
            AddParameter(
                parameters,
                "serviceTo",
                serviceTo.Value.ToString("O", CultureInfo.InvariantCulture));
        }

        AddParameter(
            parameters,
            "page",
            page.ToString(CultureInfo.InvariantCulture));

        AddParameter(
            parameters,
            "pageSize",
            pageSize.ToString(CultureInfo.InvariantCulture));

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
            $"{Uri.EscapeDataString(name)}={Uri.EscapeDataString(value)}");
    }

    private static void EnsureValidId(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid claim identifier is required.",
                nameof(id));
        }
    }
}
