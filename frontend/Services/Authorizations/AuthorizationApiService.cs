
using insureflow_portal.Models.Authorizations;
using insureflow_portal.Services.Api;

namespace insureflow_portal.Services.Authorizations;

public sealed class AuthorizationApiService(IApiClient apiClient)
    : IAuthorizationApiService
{
    private const string BaseEndpoint = "api/v1/authorizations";

    public Task<List<AuthorizationDto>?> GetAuthorizationsAsync(
        string? search = null,
        string? status = null,
        string? priority = null,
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

        if (!string.IsNullOrWhiteSpace(priority))
            parameters.Add($"Priority={Uri.EscapeDataString(priority.Trim())}");

        return apiClient.GetAsync<List<AuthorizationDto>>(
            $"{BaseEndpoint}?{string.Join("&", parameters)}");
    }

    public Task<AuthorizationDto?> GetAuthorizationByIdAsync(Guid id) =>
        apiClient.GetAsync<AuthorizationDto>($"{BaseEndpoint}/{id}");

    public Task<AuthorizationDto?> CreateAuthorizationAsync(
        CreateAuthorizationRequest request) =>
        apiClient.PostAsync<CreateAuthorizationRequest, AuthorizationDto>(
            BaseEndpoint, request);

    public async Task UpdateAuthorizationAsync(
        Guid id,
        UpdateAuthorizationRequest request)
    {
        await apiClient.PutAsync<UpdateAuthorizationRequest, object>(
            $"{BaseEndpoint}/{id}", request);
    }

    public async Task AddServiceLineAsync(
        Guid id,
        AddAuthorizationServiceLineRequest request)
    {
        await apiClient.PostAsync<AddAuthorizationServiceLineRequest, object>(
            $"{BaseEndpoint}/{id}/services", request);
    }

    public Task<List<AuthorizationServiceLineDto>?> GetServiceLinesAsync(
        Guid id) =>
        apiClient.GetAsync<List<AuthorizationServiceLineDto>>(
            $"{BaseEndpoint}/{id}/services");

    public async Task UpdateServiceLineAsync(
        Guid id,
        long serviceId,
        UpdateAuthorizationServiceLineRequest request)
    {
        await apiClient.PutAsync<UpdateAuthorizationServiceLineRequest, object>(
            $"{BaseEndpoint}/{id}/services/{serviceId}", request);
    }

    public Task DeleteServiceLineAsync(Guid id, long serviceId) =>
        apiClient.DeleteAsync($"{BaseEndpoint}/{id}/services/{serviceId}");

    public async Task AddDiagnosisAsync(
        Guid id,
        AddAuthorizationDiagnosisRequest request)
    {
        await apiClient.PostAsync<AddAuthorizationDiagnosisRequest, object>(
            $"{BaseEndpoint}/{id}/diagnoses", request);
    }

    public Task<List<AuthorizationDiagnosisDto>?> GetDiagnosesAsync(
        Guid id) =>
        apiClient.GetAsync<List<AuthorizationDiagnosisDto>>(
            $"{BaseEndpoint}/{id}/diagnoses");

    public Task DeleteDiagnosisAsync(Guid id, long diagnosisId) =>
        apiClient.DeleteAsync($"{BaseEndpoint}/{id}/diagnoses/{diagnosisId}");

    public Task<List<AuthorizationDocumentDto>?> GetDocumentsAsync(
        Guid id) =>
        apiClient.GetAsync<List<AuthorizationDocumentDto>>(
            $"{BaseEndpoint}/{id}/documents");

    public async Task AddDocumentAsync(
        Guid id,
        AddAuthorizationDocumentRequest request)
    {
        await apiClient.PostAsync<AddAuthorizationDocumentRequest, object>(
            $"{BaseEndpoint}/{id}/documents", request);
    }

    public Task DeleteDocumentAsync(Guid id, long documentId) =>
        apiClient.DeleteAsync($"{BaseEndpoint}/{id}/documents/{documentId}");

    public Task<List<AuthorizationHistoryDto>?> GetHistoryAsync(Guid id) =>
        apiClient.GetAsync<List<AuthorizationHistoryDto>>(
            $"{BaseEndpoint}/{id}/history");

    public Task<List<AuthorizationNoteDto>?> GetNotesAsync(Guid id) =>
        apiClient.GetAsync<List<AuthorizationNoteDto>>(
            $"{BaseEndpoint}/{id}/notes");

    public async Task AddNoteAsync(
        Guid id,
        AddAuthorizationNoteRequest request)
    {
        await apiClient.PostAsync<AddAuthorizationNoteRequest, object>(
            $"{BaseEndpoint}/{id}/notes", request);
    }

    public async Task SubmitAsync(Guid id, string? note = null)
    {
        await apiClient.PostAsync<AuthorizationActionRequest, object>(
            $"{BaseEndpoint}/{id}/submit",
            new AuthorizationActionRequest(note));
    }

    public async Task ApproveAsync(Guid id, string? note = null)
    {
        await apiClient.PostAsync<AuthorizationActionRequest, object>(
            $"{BaseEndpoint}/{id}/approve",
            new AuthorizationActionRequest(note));
    }

    public async Task DenyAsync(Guid id, string reason)
    {
        await apiClient.PostAsync<DenyAuthorizationRequest, object>(
            $"{BaseEndpoint}/{id}/deny",
            new DenyAuthorizationRequest(reason));
    }

    public async Task CancelAsync(Guid id, string? note = null)
    {
        await apiClient.PostAsync<AuthorizationActionRequest, object>(
            $"{BaseEndpoint}/{id}/cancel",
            new AuthorizationActionRequest(note));
    }

    public async Task CreateAppealAsync(
        Guid id,
        CreateAuthorizationAppealRequest request)
    {
        await apiClient.PostAsync<CreateAuthorizationAppealRequest, object>(
            $"{BaseEndpoint}/{id}/appeal", request);
    }
}
