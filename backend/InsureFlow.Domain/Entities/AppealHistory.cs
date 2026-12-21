using InsureFlow.Domain.Common;

namespace InsureFlow.Domain.Entities;

public sealed class AppealHistory : AuditableEntity
{
    private AppealHistory()
    {
    }

    public AppealHistory(
        long tenantId,
        long appealId,
        string fromStatus,
        string toStatus,
        string description,
        long? performedByUserId = null)
    {
        if (tenantId <= 0)
            throw new ArgumentOutOfRangeException(nameof(tenantId));

        if (appealId <= 0)
            throw new ArgumentOutOfRangeException(nameof(appealId));

        if (string.IsNullOrWhiteSpace(fromStatus))
            throw new ArgumentException(
                "Previous status is required.",
                nameof(fromStatus));

        if (string.IsNullOrWhiteSpace(toStatus))
            throw new ArgumentException(
                "New status is required.",
                nameof(toStatus));

        TenantId = tenantId;
        AppealId = appealId;
        FromStatus = fromStatus.Trim().ToUpperInvariant();
        ActivityType = toStatus.Trim().ToUpperInvariant();
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        PerformedByUserId = performedByUserId;
        ActivityDateUtc = DateTime.UtcNow;
    }

    public long TenantId { get; private set; }

    public long AppealId { get; private set; }

    public string FromStatus { get; private set; } = string.Empty;

    // Existing property retained for compatibility.
    // It represents the resulting status stored in to_status.
    public string ActivityType { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    public long? PerformedByUserId { get; private set; }

    public DateTime ActivityDateUtc { get; private set; }
}