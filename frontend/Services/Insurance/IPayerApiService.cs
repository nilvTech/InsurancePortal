
using insureflow_portal.Models.Insurance;

namespace insureflow_portal.Services.Insurance;

public interface IPayerApiService
{
    Task<List<PayerDto>?> GetPayersAsync(
        string? search = null,
        string? type = null,
        string? status = null,
        int page = 1,
        int pageSize = 100);

    Task<PayerDto?> GetPayerByIdAsync(Guid id);

    Task<PayerDto?> CreatePayerAsync(CreatePayerRequest request);

    Task UpdatePayerAsync(Guid id, UpdatePayerRequest request);

    Task DeletePayerAsync(Guid id);

    Task ActivatePayerAsync(Guid id);
}
