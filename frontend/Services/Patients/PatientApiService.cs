using insureflow_portal.Models.Patients;
using insureflow_portal.Services.Api;

namespace insureflow_portal.Services.Patients;

public sealed class PatientApiService(IApiClient apiClient)
    : IPatientApiService
{
    private const string BaseEndpoint = "api/v1/patients";

    public Task<List<PatientDto>?> GetPatientsAsync(
        string? search = null,
        string? status = null,
        int page = 1,
        int pageSize = 25)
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

        return apiClient.GetAsync<List<PatientDto>>(
            $"{BaseEndpoint}?{string.Join("&", parameters)}");
    }

    public Task<PatientDto?> GetPatientByIdAsync(Guid id)
    {
        return apiClient.GetAsync<PatientDto>(
            $"{BaseEndpoint}/{id}");
    }

    public Task<PatientDto?> CreatePatientAsync(
        CreatePatientRequest request)
    {
        return apiClient.PostAsync<CreatePatientRequest, PatientDto>(
            BaseEndpoint, request);
    }

    public async Task UpdatePatientAsync(
        Guid id,
        UpdatePatientRequest request)
    {
        await apiClient.PutAsync<UpdatePatientRequest, PatientDto>(
            $"{BaseEndpoint}/{id}", request);
    }
}