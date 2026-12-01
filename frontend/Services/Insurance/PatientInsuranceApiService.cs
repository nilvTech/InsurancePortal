
using insureflow_portal.Models.Insurance;
using insureflow_portal.Services.Api;

namespace insureflow_portal.Services.Insurance;

public sealed class PatientInsuranceApiService(IApiClient apiClient)
    : IPatientInsuranceApiService
{
    private const string BaseEndpoint = "api/v1/patient-insurances";

    public Task<List<PatientInsuranceDto>?> GetPatientInsurancesAsync(
        string? search = null,
        string? status = null,
        string? insuranceType = null,
        string? coveragePriority = null,
        string? eligibilityStatus = null,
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

        if (!string.IsNullOrWhiteSpace(insuranceType))
            parameters.Add($"InsuranceType={Uri.EscapeDataString(insuranceType.Trim())}");

        if (!string.IsNullOrWhiteSpace(coveragePriority))
            parameters.Add($"CoveragePriority={Uri.EscapeDataString(coveragePriority.Trim())}");

        if (!string.IsNullOrWhiteSpace(eligibilityStatus))
            parameters.Add($"EligibilityStatus={Uri.EscapeDataString(eligibilityStatus.Trim())}");

        return apiClient.GetAsync<List<PatientInsuranceDto>>(
            $"{BaseEndpoint}?{string.Join("&", parameters)}");
    }

    public Task<PatientInsuranceDto?> GetPatientInsuranceByIdAsync(Guid id)
    {
        return apiClient.GetAsync<PatientInsuranceDto>(
            $"{BaseEndpoint}/{id}");
    }

    public Task<PatientInsuranceDto?> CreatePatientInsuranceAsync(
        CreatePatientInsuranceRequest request)
    {
        return apiClient.PostAsync<CreatePatientInsuranceRequest, PatientInsuranceDto>(
            BaseEndpoint,
            request);
    }

    public Task<PatientInsuranceDto?> UpdatePatientInsuranceAsync(
        Guid id,
        UpdatePatientInsuranceRequest request)
    {
        return apiClient.PutAsync<UpdatePatientInsuranceRequest, PatientInsuranceDto>(
            $"{BaseEndpoint}/{id}",
            request);
    }

    public Task DeletePatientInsuranceAsync(Guid id)
    {
        return apiClient.DeleteAsync($"{BaseEndpoint}/{id}");
    }

    public async Task ActivatePatientInsuranceAsync(Guid id)
    {
        await apiClient.PostAsync<object, object?>(
            $"{BaseEndpoint}/{id}/activate",
            new { });
    }

    public async Task DeactivatePatientInsuranceAsync(Guid id)
    {
        await apiClient.PostAsync<object, object?>(
            $"{BaseEndpoint}/{id}/deactivate",
            new { });
    }

    public async Task MarkEligibilityVerifiedAsync(Guid id)
    {
        await apiClient.PostAsync<object, object?>(
            $"{BaseEndpoint}/{id}/eligibility/verified",
            new { });
    }

    public async Task MarkEligibilityInactiveAsync(Guid id)
    {
        await apiClient.PostAsync<object, object?>(
            $"{BaseEndpoint}/{id}/eligibility/inactive",
            new { });
    }

    public async Task MarkEligibilityErrorAsync(Guid id)
    {
        await apiClient.PostAsync<object, object?>(
            $"{BaseEndpoint}/{id}/eligibility/error",
            new { });
    }
}
