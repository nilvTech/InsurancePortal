
namespace InsureFlow.Contracts.Auth;

public sealed record LoginRequestDto(
    string Username,
    string Password);
