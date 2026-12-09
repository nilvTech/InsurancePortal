using insureflow_portal.Models.Eligibility;
using insureflow_portal.Services.Api;

namespace insureflow_portal.Services.Eligibility;

public sealed class EligibilityApiService(IApiClient apiClient)
    : IEligibilityApiService
{
    private const string BaseEndpoint = "api/v1/eligibility";

    public Task<EligibilityListResponse?> GetRequestsAsync(
        int pageNumber = 1,
        int pageSize = 20,
        string? status = null)
    {
        var query = $"pageNumber={pageNumber}&pageSize={pageSize}";

        if (!string.IsNullOrWhiteSpace(status))
            query += $"&status={Uri.EscapeDataString(status)}";

        return apiClient.GetAsync<EligibilityListResponse>(
            $"{BaseEndpoint}/requests?{query}");
    }

    public Task<EligibilityRequestDto?> GetByIdAsync(long id) =>
        apiClient.GetAsync<EligibilityRequestDto>(
            $"{BaseEndpoint}/requests/{id}");

    public Task<EligibilityRequestDto?> CreateAsync(
        CreateEligibilityRequest request) =>
        apiClient.PostAsync<CreateEligibilityRequest, EligibilityRequestDto>(
            $"{BaseEndpoint}/requests",
            request);

    public Task<EligibilityRequestDto?> MarkProcessingAsync(long id) =>
        apiClient.PostAsync<object, EligibilityRequestDto>(
            $"{BaseEndpoint}/requests/{id}/processing",
            new { });

    public Task<EligibilityRequestDto?> RecordResponseAsync(
        long id,
        RecordEligibilityResponseRequest request) =>
        apiClient.PostAsync<RecordEligibilityResponseRequest, EligibilityRequestDto>(
            $"{BaseEndpoint}/requests/{id}/response",
            request);

    public Task<EligibilityRequestDto?> RetryAsync(long id) =>
        apiClient.PostAsync<object, EligibilityRequestDto>(
            $"{BaseEndpoint}/requests/{id}/retry",
            new { });

    public Task<EligibilityRequestDto?> CancelAsync(long id) =>
        apiClient.PostAsync<object, EligibilityRequestDto>(
            $"{BaseEndpoint}/requests/{id}/cancel",
            new { });

    public Task<IReadOnlyList<EligibilityHistoryDto>?> GetHistoryAsync(long id) =>
        apiClient.GetAsync<IReadOnlyList<EligibilityHistoryDto>>(
            $"{BaseEndpoint}/requests/{id}/history");

    public Task<EligibilityListResponse?> GetFailuresAsync(
        int pageNumber = 1,
        int pageSize = 20) =>
        apiClient.GetAsync<EligibilityListResponse>(
            $"{BaseEndpoint}/failures?pageNumber={pageNumber}&pageSize={pageSize}");

    public Task<IReadOnlyList<EligibilityHistoryDto>?> GetAllHistoryAsync(
        int pageNumber = 1,
        int pageSize = 20) =>
        apiClient.GetAsync<IReadOnlyList<EligibilityHistoryDto>>(
            $"{BaseEndpoint}/history?pageNumber={pageNumber}&pageSize={pageSize}");
}