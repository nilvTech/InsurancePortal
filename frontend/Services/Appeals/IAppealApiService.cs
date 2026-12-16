using insureflow_portal.Models.Appeals;

namespace insureflow_portal.Services.Appeals;

public interface IAppealApiService
{
    Task<List<AppealDto>?> GetAppealsAsync(
        string? search = null,
        string? status = null,
        Guid? denialExternalId = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
}
