
using insureflow_portal.Models.Insurance;

namespace insureflow_portal.Services.Insurance;

public interface IPatientInsuranceApiService
{
    Task<List<PatientInsuranceDto>?> GetPatientInsurancesAsync(
        string? search = null,
        string? status = null,
        string? insuranceType = null,
        string? coveragePriority = null,
        string? eligibilityStatus = null,
        int page = 1,
        int pageSize = 100);

    Task<PatientInsuranceDto?> GetPatientInsuranceByIdAsync(Guid id);

    Task<PatientInsuranceDto?> CreatePatientInsuranceAsync(
        CreatePatientInsuranceRequest request);

    Task<PatientInsuranceDto?> UpdatePatientInsuranceAsync(
        Guid id,
        UpdatePatientInsuranceRequest request);

    Task DeletePatientInsuranceAsync(Guid id);

    Task ActivatePatientInsuranceAsync(Guid id);

    Task DeactivatePatientInsuranceAsync(Guid id);

    Task MarkEligibilityVerifiedAsync(Guid id);

    Task MarkEligibilityInactiveAsync(Guid id);

    Task MarkEligibilityErrorAsync(Guid id);
}
