using InsureFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsureFlow.Infrastructure.Persistence.Configurations;

public sealed class DenialResolutionConfiguration
    : IEntityTypeConfiguration<DenialResolution>
{
    public void Configure(EntityTypeBuilder<DenialResolution> builder)
    {
        builder.ToTable("denial_resolutions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        // The existing table has no GUID or audit columns.
        builder.Ignore(x => x.ExternalId);
        builder.Ignore(x => x.CreatedAtUtc);
        builder.Ignore(x => x.UpdatedAtUtc);
        builder.Ignore(x => x.CreatedByUserId);
        builder.Ignore(x => x.UpdatedByUserId);

        builder.Property(x => x.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(x => x.DenialId)
            .HasColumnName("denial_id")
            .IsRequired();

        builder.Property(x => x.ResolutionType)
            .HasColumnName("resolution_type")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.ResolutionNotes)
            .HasColumnName("resolution_note")
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.Property(x => x.ResolvedAmount)
            .HasColumnName("recovered_amount")
            .HasPrecision(12, 2);

        builder.Property(x => x.ResolutionDateUtc)
            .HasColumnName("resolved_at")
            .HasColumnType("datetime(6)")
            .IsRequired();

        builder.Property(x => x.ResolvedByUserId)
            .HasColumnName("resolved_by_user_id");

        builder.HasOne<Denial>()
            .WithMany()
            .HasForeignKey(x => x.DenialId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.TenantId);
        builder.HasIndex(x => x.DenialId);
        builder.HasIndex(x => x.ResolutionDateUtc);
    }
}