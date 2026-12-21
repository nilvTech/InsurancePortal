
using InsureFlow.Api.Security;
using InsureFlow.Contracts.Auth;
using InsureFlow.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsureFlow.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(
    InsureFlowDbContext db,
    JwtTokenGenerator tokenGenerator) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequestDto request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Username) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new
            {
                message = "Username and password are required."
            });
        }

        if (!db.CurrentTenantId.HasValue)
        {
            return BadRequest(new
            {
                message = "Tenant context is required for login."
            });
        }

        var username = request.Username.Trim();

        var user = await db.Users
            .Include(x => x.Role)
            .SingleOrDefaultAsync(
                x => x.Username == username && x.IsActive,
                cancellationToken);

        if (user is null ||
            !PasswordHasher.Verify(request.Password, user.PasswordHash) ||
            !user.Role.IsActive)
        {
            return Unauthorized(new
            {
                message = "Invalid username or password."
            });
        }

        user.RecordLogin();

        await db.SaveChangesAsync(cancellationToken);

        var (token, expiresAtUtc) = tokenGenerator.Generate(user);

        var response = new LoginResponseDto(
            true,
            "Login successful.",
            token,
            expiresAtUtc,
            user.ExternalId,
            user.Username,
            user.Email,
            user.Role.Name);

        return Ok(response);
    }
}
