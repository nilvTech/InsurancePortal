

namespace insureflow_portal.Models.Providers;

public sealed record ProviderDto(
    Guid Id,
    long TenantId,
    Guid OrganizationId,
    string Code,
    string FirstName,
    string? MiddleName,
    string LastName,
    string? Credential,
    string Npi,
    string? Specialty,
    string? Department,
    string? Phone,
    string? Email,
    string Status,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);

public sealed record CreateProviderRequest(
    Guid OrganizationId,
    string Code,
    string FirstName,
    string? MiddleName,
    string LastName,
    string? Credential,
    string Npi,
    string? Specialty,
    string? Department,
    string? Phone,
    string? Email);

public sealed record UpdateProviderRequest(
    string FirstName,
    string? MiddleName,
    string LastName,
    string? Credential,
    string? Specialty,
    string? Department,
    string? Phone,
    string? Email);
