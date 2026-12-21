
using InsureFlow.Application.Persistence;
using InsureFlow.Domain.Entities;
using InsureFlow.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace InsureFlow.Infrastructure.Persistence.Repositories;

public sealed class ProviderRepository : IProviderRepository
{
    private readonly InsureFlowDbContext _dbContext;

    public ProviderRepository(
        InsureFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Provider>> GetPagedAsync(
        string? search,
        string? status,
        long? organizationId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        // Tenant isolation is automatically applied by the DbContext
        // global query filter. Do not bypass it here.
        var query = _dbContext.Providers
            .Include(x => x.Organization)
            .AsNoTracking()
            .AsQueryable();

        // Search filters.
        if (!string.IsNullOrWhiteSpace(search))
        {
            var normalizedSearch = search.Trim();

            query = query.Where(x =>
                x.Code.Contains(normalizedSearch) ||
                x.FirstName.Contains(normalizedSearch) ||
                (x.MiddleName != null &&
                 x.MiddleName.Contains(normalizedSearch)) ||
                x.LastName.Contains(normalizedSearch) ||
                x.Npi.Contains(normalizedSearch) ||
                (x.Specialty != null &&
                 x.Specialty.Contains(normalizedSearch)));
        }

        // Status filter.
        // Compare the enum directly so EF Core can translate it
        // using the configured database value conversion.
        if (!string.IsNullOrWhiteSpace(status))
        {
            var normalizedStatus = status.Trim();

            if (!Enum.TryParse<RecordStatus>(
                    normalizedStatus,
                    ignoreCase: true,
                    out var parsedStatus) ||
                !Enum.IsDefined(typeof(RecordStatus), parsedStatus))
            {
                return [];
            }

            query = query.Where(x => x.Status == parsedStatus);
        }

        // Organization filter.
        if (organizationId.HasValue)
        {
            query = query.Where(x =>
                x.OrganizationId == organizationId.Value);
        }

        // Pagination safeguards.
        var normalizedPage = Math.Max(1, page);
        var normalizedPageSize = Math.Clamp(pageSize, 1, 100);

        return await query
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ThenBy(x => x.Code)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<Provider?> GetByExternalIdAsync(
        Guid externalId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Providers
            .Include(x => x.Organization)
            .FirstOrDefaultAsync(
                x => x.ExternalId == externalId,
                cancellationToken);
    }

    public async Task<Provider?> GetByIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Providers
            .Include(x => x.Organization)
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<bool> ExistsByCodeAsync(
        string code,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Providers
            .AnyAsync(
                x => x.Code == code,
                cancellationToken);
    }

    public async Task<bool> ExistsByNpiAsync(
        string npi,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Providers
            .AnyAsync(
                x => x.Npi == npi,
                cancellationToken);
    }

    public async Task AddAsync(
        Provider provider,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Providers.AddAsync(
            provider,
            cancellationToken);
    }

    public Task UpdateAsync(
        Provider provider,
        CancellationToken cancellationToken = default)
    {
        _dbContext.Providers.Update(provider);

        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _dbContext.SaveChangesAsync(
            cancellationToken);
    }
}
