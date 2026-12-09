
using insureflow_portal.Models.Authorizations;

namespace insureflow_portal.Services.Authorizations;

public interface IAuthorizationApiService
{
    Task<List<AuthorizationDto>?> GetAuthorizationsAsync(
        string? search = null,
        string? status = null,
        string? priority = null,
        int page = 1,
        int pageSize = 25);

    Task<AuthorizationDto?> GetAuthorizationByIdAsync(Guid id);

    Task<AuthorizationDto?> CreateAuthorizationAsync(
        CreateAuthorizationRequest request);

    Task UpdateAuthorizationAsync(
        Guid id,
        UpdateAuthorizationRequest request);

    Task AddServiceLineAsync(
        Guid id,
        AddAuthorizationServiceLineRequest request);

    Task<List<AuthorizationServiceLineDto>?> GetServiceLinesAsync(Guid id);

    Task UpdateServiceLineAsync(
        Guid id,
        long serviceId,
        UpdateAuthorizationServiceLineRequest request);

    Task DeleteServiceLineAsync(Guid id, long serviceId);

    Task AddDiagnosisAsync(
        Guid id,
        AddAuthorizationDiagnosisRequest request);

    Task<List<AuthorizationDiagnosisDto>?> GetDiagnosesAsync(Guid id);

    Task DeleteDiagnosisAsync(Guid id, long diagnosisId);

    Task<List<AuthorizationDocumentDto>?> GetDocumentsAsync(Guid id);

    Task AddDocumentAsync(
        Guid id,
        AddAuthorizationDocumentRequest request);

    Task DeleteDocumentAsync(Guid id, long documentId);

    Task<List<AuthorizationHistoryDto>?> GetHistoryAsync(Guid id);

    Task<List<AuthorizationNoteDto>?> GetNotesAsync(Guid id);

    Task AddNoteAsync(
        Guid id,
        AddAuthorizationNoteRequest request);

    Task SubmitAsync(Guid id, string? note = null);

    Task ApproveAsync(Guid id, string? note = null);

    Task DenyAsync(Guid id, string reason);

    Task CancelAsync(Guid id, string? note = null);

    Task CreateAppealAsync(
        Guid id,
        CreateAuthorizationAppealRequest request);
}
