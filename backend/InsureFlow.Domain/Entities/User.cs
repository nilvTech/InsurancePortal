
using InsureFlow.Domain.Common;

namespace InsureFlow.Domain.Entities;

public sealed class User : AuditableEntity
{
    private User() { }

    public User(
        long tenantId,
        long roleId,
        string username,
        string email,
        string passwordHash)
    {
        if (tenantId <= 0)
            throw new ArgumentException("Tenant is required.");

        if (roleId <= 0)
            throw new ArgumentException("Role is required.");

        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("Username is required.");

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required.");

        TenantId = tenantId;
        RoleId = roleId;
        Username = username.Trim();
        Email = email.Trim().ToLowerInvariant();
        PasswordHash = passwordHash;
        IsActive = true;
        ExternalId = Guid.NewGuid();
    }

    public Guid ExternalId { get; private set; }

    public long TenantId { get; private set; }

    public long RoleId { get; private set; }

    public string Username { get; private set; } = null!;

    public string Email { get; private set; } = null!;

    public string PasswordHash { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public DateTime? LastLoginAtUtc { get; private set; }

    public Role Role { get; private set; } = null!;

    public void UpdatePassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash is required.");

        PasswordHash = passwordHash;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void RecordLogin()
    {
        LastLoginAtUtc = DateTime.UtcNow;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
