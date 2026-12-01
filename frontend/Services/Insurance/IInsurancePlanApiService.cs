
using insureflow_portal.Models.Insurance;

namespace insureflow_portal.Services.Insurance;

public interface IInsurancePlanApiService
{
    Task<List<InsurancePlanDto>?> GetPlansAsync(
        string? search = null,
        string? status = null,
        string? planType = null,
        string? networkType = null,
        Guid? payerId = null,
        int page = 1,
        int pageSize = 100);

    Task<InsurancePlanDto?> GetPlanByIdAsync(Guid id);

    Task<InsurancePlanDto?> CreatePlanAsync(
        CreateInsurancePlanRequest request);

    Task UpdatePlanAsync(
        Guid id,
        UpdateInsurancePlanRequest request);

    Task DeletePlanAsync(Guid id);

    Task ActivatePlanAsync(Guid id);
}
