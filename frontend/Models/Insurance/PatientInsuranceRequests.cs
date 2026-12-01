
namespace insureflow_portal.Models.Insurance;

public sealed record CreatePatientInsuranceRequest(
    Guid PatientId,
    Guid PayerId,
    Guid? InsurancePlanId,
    string InsuranceType,
    string CoveragePriority,
    string MemberId,
    string? GroupNumber,
    string? SubscriberId,
    string? SubscriberFirstName,
    string? SubscriberLastName,
    string SubscriberRelationship,
    DateTime? EffectiveDate,
    DateTime? TerminationDate,
    string? PayerIdDisplay);

public sealed record UpdatePatientInsuranceRequest(
    Guid PayerId,
    Guid? InsurancePlanId,
    string InsuranceType,
    string CoveragePriority,
    string InsuranceStatus,
    string MemberId,
    string? GroupNumber,
    string? SubscriberId,
    string? SubscriberFirstName,
    string? SubscriberLastName,
    string SubscriberRelationship,
    DateTime? EffectiveDate,
    DateTime? TerminationDate,
    string? PayerIdDisplay);
