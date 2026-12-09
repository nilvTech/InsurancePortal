namespace insureflow_portal.Models.Eligibility;

public sealed class CreateEligibilityRequest
{
    public long PatientId { get; set; }
    public long PatientInsuranceId { get; set; }
    public long PayerId { get; set; }
    public string? RequestNumber { get; set; }
    public string RequestType { get; set; } = "Manual";
    public string Source { get; set; } = "API";
    public string? TraceId { get; set; }
    public string? RawRequest { get; set; }
}

public sealed class RecordEligibilityResponseRequest
{
    public string Status { get; set; } = "Verified";
    public string? PayerReference { get; set; }
    public string? CoverageStatus { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public DateTime? TerminationDate { get; set; }
    public decimal? DeductibleIndividual { get; set; }
    public decimal? DeductibleRemaining { get; set; }
    public decimal? Copay { get; set; }
    public decimal? CoinsurancePercent { get; set; }
    public string? ResponseMessage { get; set; }
    public string? RawResponse { get; set; }
    public IReadOnlyList<CreateEligibilityBenefitRequest> Benefits { get; set; }
        = Array.Empty<CreateEligibilityBenefitRequest>();
}

public sealed class CreateEligibilityBenefitRequest
{
    public string Category { get; set; } = string.Empty;
    public string? ServiceTypeCode { get; set; }
    public string? Description { get; set; }
    public string? CoverageLevel { get; set; }
    public decimal? Copay { get; set; }
    public decimal? CoinsurancePercent { get; set; }
    public decimal? Deductible { get; set; }
    public decimal? Remaining { get; set; }
    public string Status { get; set; } = "Covered";
}

public sealed class EligibilityRequestDto
{
    public long Id { get; set; }
    public Guid ExternalId { get; set; }
    public long TenantId { get; set; }
    public long PatientId { get; set; }
    public long PatientInsuranceId { get; set; }
    public long PayerId { get; set; }
    public string RequestNumber { get; set; } = "";
    public string RequestType { get; set; } = "";
    public string Status { get; set; } = "";
    public string Source { get; set; } = "";
    public DateTime RequestedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
    public string? TraceId { get; set; }
    public EligibilityResponseDto? Response { get; set; }
    public IReadOnlyList<EligibilityHistoryDto> History { get; set; }
        = Array.Empty<EligibilityHistoryDto>();
}

public sealed class EligibilityResponseDto
{
    public long Id { get; set; }
    public Guid ExternalId { get; set; }
    public long TenantId { get; set; }
    public long EligibilityRequestId { get; set; }
    public string Status { get; set; } = "";
    public string? PayerReference { get; set; }
    public string? CoverageStatus { get; set; }
    public DateTime? EffectiveDate { get; set; }
    public DateTime? TerminationDate { get; set; }
    public decimal? DeductibleIndividual { get; set; }
    public decimal? DeductibleRemaining { get; set; }
    public decimal? Copay { get; set; }
    public decimal? CoinsurancePercent { get; set; }
    public string? ResponseMessage { get; set; }
    public DateTime RespondedAt { get; set; }
    public IReadOnlyList<EligibilityBenefitDto> Benefits { get; set; }
        = Array.Empty<EligibilityBenefitDto>();
}

public sealed class EligibilityBenefitDto
{
    public long Id { get; set; }
    public Guid ExternalId { get; set; }
    public long TenantId { get; set; }
    public long EligibilityResponseId { get; set; }
    public string Category { get; set; } = "";
    public string? ServiceTypeCode { get; set; }
    public string? Description { get; set; }
    public string? CoverageLevel { get; set; }
    public decimal? Copay { get; set; }
    public decimal? CoinsurancePercent { get; set; }
    public decimal? Deductible { get; set; }
    public decimal? Remaining { get; set; }
    public string Status { get; set; } = "";
}

public sealed class EligibilityHistoryDto
{
    public long Id { get; set; }
    public Guid ExternalId { get; set; }
    public long TenantId { get; set; }
    public long EligibilityRequestId { get; set; }
    public string FromStatus { get; set; } = "";
    public string ToStatus { get; set; } = "";
    public string? Reason { get; set; }
    public DateTime ChangedAt { get; set; }
    public long? ChangedByUserId { get; set; }
}

public sealed class EligibilityListResponse
{
    public IReadOnlyList<EligibilityRequestDto> Items { get; set; }
        = Array.Empty<EligibilityRequestDto>();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => PageSize <= 0
        ? 0
        : (int)Math.Ceiling(TotalCount / (double)PageSize);
}