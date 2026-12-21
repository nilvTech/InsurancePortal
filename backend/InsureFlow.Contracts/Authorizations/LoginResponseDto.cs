
namespace InsureFlow.Contracts.Auth;

public sealed record LoginResponseDto(
    bool Success,
    string Message,
    string? AccessToken,
    DateTime? ExpiresAtUtc,
    Guid? UserId,
    string? Username,
    string? Email,
    string? Role);
