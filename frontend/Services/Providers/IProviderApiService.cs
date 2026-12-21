
using insureflow_portal.Models.Providers;

namespace insureflow_portal.Services.Providers;

public interface IProviderApiService
{
    Task<List<ProviderDto>?> GetProvidersAsync(
        string? search = null,
        string? status = null,
        Guid? organizationId = null,
        int page = 1,
        int pageSize = 100);

    Task<ProviderDto?> GetProviderByIdAsync(Guid id);

    Task<ProviderDto?> CreateProviderAsync(
        CreateProviderRequest request);

    Task UpdateProviderAsync(
        Guid id,
        UpdateProviderRequest request);

    Task DeactivateProviderAsync(Guid id);
}

