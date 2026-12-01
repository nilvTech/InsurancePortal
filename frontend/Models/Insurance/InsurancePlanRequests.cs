
namespace insureflow_portal.Models.Insurance;

public sealed record CreateInsurancePlanRequest(
    Guid PayerId,
    string PlanCode,
    string PlanName,
    string PlanType,
    string? NetworkType);

public sealed record UpdateInsurancePlanRequest(
    Guid PayerId,
    string PlanCode,
    string PlanName,
    string PlanType,
    string? NetworkType);
