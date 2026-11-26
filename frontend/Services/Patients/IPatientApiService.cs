using insureflow_portal.Models.Patients;

namespace insureflow_portal.Services.Patients;

public interface IPatientApiService
{
    Task<List<PatientDto>?> GetPatientsAsync(
        string? search = null,
        string? status = null,
        int page = 1,
        int pageSize = 25);

    Task<PatientDto?> GetPatientByIdAsync(Guid id);

    Task<PatientDto?> CreatePatientAsync(CreatePatientRequest request);

    Task UpdatePatientAsync(Guid id, UpdatePatientRequest request);
}