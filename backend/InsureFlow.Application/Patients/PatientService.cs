
using InsureFlow.Application.Abstractions;
using InsureFlow.Application.Persistence;
using InsureFlow.Application.Tenants;
using InsureFlow.Contracts.Patients;
using InsureFlow.Domain.Entities;
using InsureFlow.Domain.Enums;

namespace InsureFlow.Application.Patients;

public sealed class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IProviderRepository _providerRepository;
    private readonly ITenantContext _tenantContext;
    private readonly IAuditService _auditService;

    public PatientService(
        IPatientRepository patientRepository,
        IProviderRepository providerRepository,
        ITenantContext tenantContext,
        IAuditService auditService)
    {
        _patientRepository = patientRepository;
        _providerRepository = providerRepository;
        _tenantContext = tenantContext;
        _auditService = auditService;
    }

    public async Task<IReadOnlyList<PatientDto>> GetPagedAsync(
        PatientListRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var page = request.Page < 1 ? 1 : request.Page;

        var pageSize = request.PageSize switch
        {
            < 1 => 25,
            > 100 => 100,
            _ => request.PageSize
        };

        var patients = await _patientRepository.GetPagedAsync(
            request.Search,
            request.Status,
            request.Gender,
            request.PatientClass,
            page,
            pageSize,
            cancellationToken);

        // Load providers independently using the database FK.
        var providerIds = patients
            .Where(x => x.ProviderId.HasValue)
            .Select(x => x.ProviderId!.Value)
            .Distinct()
            .ToList();

        var providers = await _providerRepository.GetByIdsAsync(
            providerIds,
            cancellationToken);

        var providerLookup = providers.ToDictionary(x => x.Id);

        return patients.Select(patient =>
        {
            providerLookup.TryGetValue(
                patient.ProviderId ?? 0,
                out var provider);

            return MapToDto(patient, provider);
        }).ToList();
    }

    public async Task<PatientDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException(
                "Patient ID is required.",
                nameof(id));
        }

        var patient = await _patientRepository.GetByExternalIdAsync(
            id,
            cancellationToken);

        if (patient is null)
        {
            return null;
        }

        var provider = patient.ProviderId.HasValue
            ? await _providerRepository.GetByIdAsync(
                patient.ProviderId.Value,
                cancellationToken)
            : null;

        return MapToDto(patient, provider);
    }

    public async Task<PatientDto> CreateAsync(
        CreatePatientRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var tenantId = RequireTenant();

        var patientId = NormalizeRequired(
            request.PatientId,
            nameof(request.PatientId),
            "Patient ID is required.");

        var mrn = NormalizeRequired(
            request.Mrn,
            nameof(request.Mrn),
            "MRN is required.");

        var accountNumber = NormalizeRequired(
            request.AccountNumber,
            nameof(request.AccountNumber),
            "Account number is required.");

        var firstName = NormalizeRequired(
            request.FirstName,
            nameof(request.FirstName),
            "Patient first name is required.");

        var lastName = NormalizeRequired(
            request.LastName,
            nameof(request.LastName),
            "Patient last name is required.");

        ValidateDateOfBirth(request.DateOfBirth);

        if (await _patientRepository.ExistsByPatientIdAsync(
                patientId,
                cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException(
                $"A patient with ID '{patientId}' already exists.");
        }

        if (await _patientRepository.ExistsByMrnAsync(
                mrn,
                cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException(
                $"A patient with MRN '{mrn}' already exists.");
        }

        if (await _patientRepository.ExistsByAccountNumberAsync(
                accountNumber,
                cancellationToken: cancellationToken))
        {
            throw new InvalidOperationException(
                $"A patient with account number '{accountNumber}' already exists.");
        }

        var gender = ParseEnum<PatientGender>(
            request.Gender,
            nameof(request.Gender));

        var patientClass = ParseEnum<PatientClass>(
            request.PatientClass,
            nameof(request.PatientClass));

        var referralSource = ParseNullableEnum<ReferralSource>(
            request.ReferralSource,
            nameof(request.ReferralSource));

        var provider = await ResolveProviderAsync(
            request.ProviderId,
            tenantId,
            cancellationToken);

        var patient = new Patient(
            tenantId,
            patientId,
            mrn,
            accountNumber,
            firstName,
            lastName,
            request.DateOfBirth);

        patient.UpdateDemographics(
            firstName,
            request.MiddleName,
            lastName,
            request.PreferredName,
            request.DateOfBirth,
            gender);

        patient.UpdatePatientInformation(
            request.RegistrationDate,
            request.LastVisitDate,
            patientClass,
            request.PreferredPharmacy,
            referralSource,
            request.Notes);

        patient.AssignProvider(provider?.Id);

        await _patientRepository.AddAsync(
            patient,
            cancellationToken);

        await _patientRepository.SaveChangesAsync(
            cancellationToken);

        await _auditService.WriteAsync(
            new AuditEntry(
                TenantId: tenantId,
                UserId: null,
                Action: "PatientCreated",
                EntityName: nameof(Patient),
                EntityId: patient.ExternalId.ToString()),
            cancellationToken);

        var savedPatient = await _patientRepository.GetByExternalIdAsync(
            patient.ExternalId,
            cancellationToken);

        var savedProvider = savedPatient?.ProviderId is long providerId
            ? await _providerRepository.GetByIdAsync(
                providerId,
                cancellationToken)
            : null;

        return MapToDto(savedPatient ?? patient, savedProvider);
    }

    public async Task<bool> UpdateAsync(
        Guid id,
        UpdatePatientRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var tenantId = RequireTenant();

        var patient = await _patientRepository.GetByExternalIdAsync(
            id,
            cancellationToken);

        if (patient is null)
        {
            return false;
        }

        var patientId = NormalizeRequired(
            request.PatientId,
            nameof(request.PatientId),
            "Patient ID is required.");

        var mrn = NormalizeRequired(
            request.Mrn,
            nameof(request.Mrn),
            "MRN is required.");

        var accountNumber = NormalizeRequired(
            request.AccountNumber,
            nameof(request.AccountNumber),
            "Account number is required.");

        var firstName = NormalizeRequired(
            request.FirstName,
            nameof(request.FirstName),
            "Patient first name is required.");

        var lastName = NormalizeRequired(
            request.LastName,
            nameof(request.LastName),
            "Patient last name is required.");

        ValidateDateOfBirth(request.DateOfBirth);

        if (await _patientRepository.ExistsByPatientIdAsync(
                patientId, id, cancellationToken))
        {
            throw new InvalidOperationException(
                $"A patient with ID '{patientId}' already exists.");
        }

        if (await _patientRepository.ExistsByMrnAsync(
                mrn, id, cancellationToken))
        {
            throw new InvalidOperationException(
                $"A patient with MRN '{mrn}' already exists.");
        }

        if (await _patientRepository.ExistsByAccountNumberAsync(
                accountNumber, id, cancellationToken))
        {
            throw new InvalidOperationException(
                $"A patient with account number '{accountNumber}' already exists.");
        }

        var gender = ParseEnum<PatientGender>(
            request.Gender,
            nameof(request.Gender));

        var patientClass = ParseEnum<PatientClass>(
            request.PatientClass,
            nameof(request.PatientClass));

        var referralSource = ParseNullableEnum<ReferralSource>(
            request.ReferralSource,
            nameof(request.ReferralSource));

        var patientStatus = patient.Status;

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            patientStatus = ParseEnum<PatientStatus>(
                request.Status,
                nameof(request.Status));

            if (!Enum.IsDefined(patientStatus))
            {
                throw new ArgumentException(
                    "Invalid patient status.",
                    nameof(request.Status));
            }
        }

        var provider = await ResolveProviderAsync(
            request.ProviderId,
            tenantId,
            cancellationToken);

        patient.UpdateIdentifiers(
            patientId,
            mrn,
            accountNumber);

        patient.UpdateDemographics(
            firstName,
            request.MiddleName,
            lastName,
            request.PreferredName,
            request.DateOfBirth,
            gender);

        patient.UpdatePatientInformation(
            request.RegistrationDate,
            request.LastVisitDate,
            patientClass,
            request.PreferredPharmacy,
            referralSource,
            request.Notes);

        patient.AssignProvider(provider?.Id);

        if (patient.Status != patientStatus)
        {
            switch (patientStatus)
            {
                case PatientStatus.Active:
                    patient.Activate();
                    break;

                case PatientStatus.Inactive:
                    patient.Deactivate();
                    break;

                case PatientStatus.Deceased:
                    patient.MarkDeceased();
                    break;

                case PatientStatus.Merged:
                    patient.MarkMerged();
                    break;

                default:
                    throw new ArgumentException(
                        "Invalid patient status.",
                        nameof(request.Status));
            }
        }

        await _patientRepository.UpdateAsync(
            patient,
            cancellationToken);

        await _patientRepository.SaveChangesAsync(
            cancellationToken);

        await _auditService.WriteAsync(
            new AuditEntry(
                TenantId: tenantId,
                UserId: null,
                Action: "PatientUpdated",
                EntityName: nameof(Patient),
                EntityId: patient.ExternalId.ToString()),
            cancellationToken);

        return true;
    }

    public Task<bool> DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return SetStatusAsync(id, false, cancellationToken);
    }

    public Task<bool> ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return SetStatusAsync(id, true, cancellationToken);
    }

    public async Task<bool> SetPortalAccessAsync(
        Guid id,
        string status,
        CancellationToken cancellationToken = default)
    {
        var tenantId = RequireTenant();

        var patient = await _patientRepository.GetByExternalIdAsync(
            id, cancellationToken);

        if (patient is null)
        {
            return false;
        }

        if (!Enum.TryParse<PortalAccessStatus>(
                status, true, out var portalStatus))
        {
            throw new ArgumentException(
                "Invalid portal access status.",
                nameof(status));
        }

        switch (portalStatus)
        {
            case PortalAccessStatus.Enabled:
                patient.EnablePortalAccess();
                break;

            case PortalAccessStatus.Disabled:
                patient.DisablePortalAccess();
                break;

            case PortalAccessStatus.Pending:
                patient.SetPortalAccessPending();
                break;

            default:
                throw new ArgumentException(
                    "Invalid portal access status.",
                    nameof(status));
        }

        await _patientRepository.UpdateAsync(patient, cancellationToken);
        await _patientRepository.SaveChangesAsync(cancellationToken);

        await _auditService.WriteAsync(
            new AuditEntry(
                TenantId: tenantId,
                UserId: null,
                Action: "PatientPortalAccessChanged",
                EntityName: nameof(Patient),
                EntityId: patient.ExternalId.ToString()),
            cancellationToken);

        return true;
    }

    public async Task<bool> SetCommunicationConsentAsync(
        Guid id,
        string status,
        CancellationToken cancellationToken = default)
    {
        var tenantId = RequireTenant();

        var patient = await _patientRepository.GetByExternalIdAsync(
            id, cancellationToken);

        if (patient is null)
        {
            return false;
        }

        if (!Enum.TryParse<CommunicationConsentStatus>(
                status, true, out var consentStatus))
        {
            throw new ArgumentException(
                "Invalid communication consent status.",
                nameof(status));
        }

        switch (consentStatus)
        {
            case CommunicationConsentStatus.Granted:
                patient.GrantCommunicationConsent();
                break;

            case CommunicationConsentStatus.Declined:
                patient.DeclineCommunicationConsent();
                break;

            case CommunicationConsentStatus.Pending:
                patient.SetCommunicationConsentPending();
                break;

            default:
                throw new ArgumentException(
                    "Invalid communication consent status.",
                    nameof(status));
        }

        await _patientRepository.UpdateAsync(patient, cancellationToken);
        await _patientRepository.SaveChangesAsync(cancellationToken);

        await _auditService.WriteAsync(
            new AuditEntry(
                TenantId: tenantId,
                UserId: null,
                Action: "PatientCommunicationConsentChanged",
                EntityName: nameof(Patient),
                EntityId: patient.ExternalId.ToString()),
            cancellationToken);

        return true;
    }

    private async Task<bool> SetStatusAsync(
        Guid id,
        bool active,
        CancellationToken cancellationToken)
    {
        var tenantId = RequireTenant();

        var patient = await _patientRepository.GetByExternalIdAsync(
            id, cancellationToken);

        if (patient is null)
        {
            return false;
        }

        if (active)
        {
            patient.Activate();
        }
        else
        {
            patient.Deactivate();
        }

        await _patientRepository.UpdateAsync(patient, cancellationToken);
        await _patientRepository.SaveChangesAsync(cancellationToken);

        await _auditService.WriteAsync(
            new AuditEntry(
                TenantId: tenantId,
                UserId: null,
                Action: active ? "PatientActivated" : "PatientDeactivated",
                EntityName: nameof(Patient),
                EntityId: patient.ExternalId.ToString()),
            cancellationToken);

        return true;
    }

    private async Task<Provider?> ResolveProviderAsync(
        Guid? providerExternalId,
        long tenantId,
        CancellationToken cancellationToken)
    {
        if (!providerExternalId.HasValue)
        {
            return null;
        }

        if (providerExternalId.Value == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid provider ID is required.",
                nameof(providerExternalId));
        }

        var provider = await _providerRepository.GetByExternalIdAsync(
            providerExternalId.Value,
            cancellationToken);

        if (provider is null || provider.TenantId != tenantId)
        {
            throw new InvalidOperationException(
                "The selected provider was not found for this tenant.");
        }

        if (provider.Status != RecordStatus.Active)
        {
            throw new InvalidOperationException(
                "Only active providers can be assigned to patients.");
        }

        return provider;
    }

    private long RequireTenant()
    {
        if (!_tenantContext.TenantId.HasValue)
        {
            throw new InvalidOperationException(
                "A tenant context is required for this operation.");
        }

        return _tenantContext.TenantId.Value;
    }

    private static string NormalizeRequired(
        string? value,
        string parameterName,
        string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(errorMessage, parameterName);
        }

        return value.Trim();
    }

    private static void ValidateDateOfBirth(DateTime dateOfBirth)
    {
        if (dateOfBirth == default)
        {
            throw new ArgumentException(
                "Date of birth is required.",
                nameof(dateOfBirth));
        }

        if (dateOfBirth.Date > DateTime.UtcNow.Date)
        {
            throw new ArgumentException(
                "Date of birth cannot be in the future.",
                nameof(dateOfBirth));
        }
    }

    private static T ParseEnum<T>(
        string? value,
        string parameterName)
        where T : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value) ||
            !Enum.TryParse<T>(value, true, out var result))
        {
            throw new ArgumentException(
                $"Invalid {typeof(T).Name}.",
                parameterName);
        }

        return result;
    }

    private static T? ParseNullableEnum<T>(
        string? value,
        string parameterName)
        where T : struct, Enum
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return ParseEnum<T>(value, parameterName);
    }

    private static PatientDto MapToDto(
        Patient patient,
        Provider? provider)
    {
        var providerName = provider is null
            ? null
            : string.Join(
                " ",
                new[]
                {
                    provider.FirstName,
                    provider.MiddleName,
                    provider.LastName
                }.Where(value => !string.IsNullOrWhiteSpace(value)));

        return new PatientDto(
            patient.ExternalId,
            patient.TenantId,
            patient.PatientId,
            patient.Mrn,
            patient.AccountNumber,
            patient.FirstName,
            patient.MiddleName,
            patient.LastName,
            patient.PreferredName,
            patient.DateOfBirth,
            patient.Gender.ToString(),
            patient.Status.ToString(),
            patient.RegistrationDate,
            patient.LastVisitDate,
            patient.PatientClass.ToString(),
            patient.PortalAccess.ToString(),
            patient.CommunicationConsent.ToString(),
            patient.PreferredPharmacy,
            patient.ReferralSource?.ToString(),
            patient.FinancialAssistance.ToString(),
            patient.Notes,
            patient.CreatedAtUtc,
            patient.UpdatedAtUtc,
            provider?.ExternalId,
            providerName,
            provider?.Specialty);
    }
}
