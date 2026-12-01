
using insureflow_portal.Models.Insurance;
using insureflow_portal.Services.Api;

namespace insureflow_portal.Services.Insurance;

public sealed class PayerApiService(IApiClient apiClient)
    : IPayerApiService
{
    private const string BaseEndpoint = "api/v1/payers";

    public Task<List<PayerDto>?> GetPayersAsync(
        string? search = null,
        string? type = null,
        string? status = null,
        int page = 1,
        int pageSize = 100)
    {
        var parameters = new List<string>
        {
            $"Page={page}",
            $"PageSize={pageSize}"
        };

        if (!string.IsNullOrWhiteSpace(search))
            parameters.Add($"Search={Uri.EscapeDataString(search.Trim())}");

        if (!string.IsNullOrWhiteSpace(type))
            parameters.Add($"Type={Uri.EscapeDataString(type.Trim())}");

        if (!string.IsNullOrWhiteSpace(status))
            parameters.Add($"Status={Uri.EscapeDataString(status.Trim())}");

        return apiClient.GetAsync<List<PayerDto>>(
            $"{BaseEndpoint}?{string.Join("&", parameters)}");
    }

    public Task<PayerDto?> GetPayerByIdAsync(Guid id)
    {
        return apiClient.GetAsync<PayerDto>(
            $"{BaseEndpoint}/{id}");
    }

    public Task<PayerDto?> CreatePayerAsync(
        CreatePayerRequest request)
    {
        return apiClient.PostAsync<CreatePayerRequest, PayerDto>(
            BaseEndpoint,
            request);
    }

    public async Task UpdatePayerAsync(
        Guid id,
        UpdatePayerRequest request)
    {
        await apiClient.PutAsync<UpdatePayerRequest, PayerDto>(
            $"{BaseEndpoint}/{id}",
            request);
    }

    public Task DeletePayerAsync(Guid id)
    {
        return apiClient.DeleteAsync($"{BaseEndpoint}/{id}");
    }

    public async Task ActivatePayerAsync(Guid id)
    {
        await apiClient.PostAsync<object, object?>(
            $"{BaseEndpoint}/{id}/activate",
            new { });
    }
}
