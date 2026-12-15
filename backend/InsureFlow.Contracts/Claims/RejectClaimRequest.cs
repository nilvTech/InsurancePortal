
namespace InsureFlow.Contracts.Claims;

public sealed record RejectClaimRequest(
    string RejectionCode,
    string RejectionMessage,
    string? Source = null);
