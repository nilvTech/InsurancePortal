using insureflow_portal.Models.Providers;
using insureflow_portal.Services.Api;

namespace insureflow_portal.Services.Providers;

public sealed class ProviderApiService(IApiClient apiClient)
    : IProviderApiService
{
    private const string BaseEndpoint = "api/v1/providers";

    public Task<List<ProviderDto>?> GetProvidersAsync(
        string? search = null,
        string? status = null,
        Guid? organizationId = null,
        int page = 1,
        int pageSize = 100)
    {
        var parameters = new List<string>
        {
            $"Page={page}",
            $"PageSize={pageSize}"
        };

        if (!string.IsNullOrWhiteSpace(search))
        {
            parameters.Add(
                $"Search={Uri.EscapeDataString(search.Trim())}");
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            parameters.Add(
                $"Status={Uri.EscapeDataString(status.Trim())}");
        }

        if (organizationId.HasValue)
        {
            parameters.Add($"OrganizationId={organizationId.Value}");
        }

        return apiClient.GetAsync<List<ProviderDto>>(
            $"{BaseEndpoint}?{string.Join("&", parameters)}");
    }

    public Task<ProviderDto?> GetProviderByIdAsync(Guid id)
    {
        return apiClient.GetAsync<ProviderDto>(
            $"{BaseEndpoint}/{id}");
    }

    public Task<ProviderDto?> CreateProviderAsync(
        CreateProviderRequest request)
    {
        return apiClient.PostAsync<CreateProviderRequest, ProviderDto>(
            BaseEndpoint,
            request);
    }

    public async Task UpdateProviderAsync(
        Guid id,
        UpdateProviderRequest request)
    {
        await apiClient.PutAsync<UpdateProviderRequest, ProviderDto>(
            $"{BaseEndpoint}/{id}",
            request);
    }

    public Task DeactivateProviderAsync(Guid id)
    {
        return apiClient.DeleteAsync($"{BaseEndpoint}/{id}");
    }
}

