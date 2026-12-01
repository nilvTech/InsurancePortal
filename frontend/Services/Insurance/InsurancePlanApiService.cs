
using insureflow_portal.Models.Insurance;
using insureflow_portal.Services.Api;

namespace insureflow_portal.Services.Insurance;

public sealed class InsurancePlanApiService(IApiClient apiClient)
    : IInsurancePlanApiService
{
    private const string BaseEndpoint = "api/v1/insurance-plans";

    public Task<List<InsurancePlanDto>?> GetPlansAsync(
        string? search = null,
        string? status = null,
        string? planType = null,
        string? networkType = null,
        Guid? payerId = null,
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

        if (!string.IsNullOrWhiteSpace(status))
            parameters.Add($"Status={Uri.EscapeDataString(status.Trim())}");

        if (!string.IsNullOrWhiteSpace(planType))
            parameters.Add($"PlanType={Uri.EscapeDataString(planType.Trim())}");

        if (!string.IsNullOrWhiteSpace(networkType))
            parameters.Add($"NetworkType={Uri.EscapeDataString(networkType.Trim())}");

        if (payerId.HasValue)
            parameters.Add($"PayerId={payerId.Value}");

        return apiClient.GetAsync<List<InsurancePlanDto>>(
            $"{BaseEndpoint}?{string.Join("&", parameters)}");
    }

    public Task<InsurancePlanDto?> GetPlanByIdAsync(Guid id)
    {
        return apiClient.GetAsync<InsurancePlanDto>(
            $"{BaseEndpoint}/{id}");
    }

    public Task<InsurancePlanDto?> CreatePlanAsync(
        CreateInsurancePlanRequest request)
    {
        return apiClient.PostAsync<CreateInsurancePlanRequest, InsurancePlanDto>(
            BaseEndpoint,
            request);
    }

    public async Task UpdatePlanAsync(
        Guid id,
        UpdateInsurancePlanRequest request)
    {
        await apiClient.PutAsync<UpdateInsurancePlanRequest, InsurancePlanDto>(
            $"{BaseEndpoint}/{id}",
            request);
    }

    public Task DeletePlanAsync(Guid id)
    {
        return apiClient.DeleteAsync($"{BaseEndpoint}/{id}");
    }

    public async Task ActivatePlanAsync(Guid id)
    {
        await apiClient.PostAsync<object, object?>(
            $"{BaseEndpoint}/{id}/activate",
            new { });
    }
}
