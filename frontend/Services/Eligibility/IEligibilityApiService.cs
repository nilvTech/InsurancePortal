using insureflow_portal.Models.Eligibility;

namespace insureflow_portal.Services.Eligibility;

public interface IEligibilityApiService
{
    Task<EligibilityListResponse?> GetRequestsAsync(
        int pageNumber = 1,
        int pageSize = 20,
        string? status = null);

    Task<EligibilityRequestDto?> GetByIdAsync(long id);

    Task<EligibilityRequestDto?> CreateAsync(
        CreateEligibilityRequest request);

    Task<EligibilityRequestDto?> MarkProcessingAsync(long id);

    Task<EligibilityRequestDto?> RecordResponseAsync(
        long id,
        RecordEligibilityResponseRequest request);

    Task<EligibilityRequestDto?> RetryAsync(long id);

    Task<EligibilityRequestDto?> CancelAsync(long id);

    Task<IReadOnlyList<EligibilityHistoryDto>?> GetHistoryAsync(long id);

    Task<EligibilityListResponse?> GetFailuresAsync(
        int pageNumber = 1,
        int pageSize = 20);

    Task<IReadOnlyList<EligibilityHistoryDto>?> GetAllHistoryAsync(
        int pageNumber = 1,
        int pageSize = 20);
}