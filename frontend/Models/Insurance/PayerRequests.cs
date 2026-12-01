
namespace insureflow_portal.Models.Insurance;

public sealed record CreatePayerRequest(
    string Code,
    string Name,
    string? PayerId,
    string Type,
    string? Phone,
    string? Website);

public sealed record UpdatePayerRequest(
    string Code,
    string Name,
    string? PayerId,
    string Type,
    string? Phone,
    string? Website);
