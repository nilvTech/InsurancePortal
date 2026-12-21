using InsureFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsureFlow.Infrastructure.Persistence.Configurations;

public sealed class AppealExternalReviewConfiguration
    : IEntityTypeConfiguration<AppealExternalReview>
{
    public void Configure(EntityTypeBuilder<AppealExternalReview> builder)
    {
        builder.ToTable("appeal_external_reviews");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ExternalId)
            .HasColumnName("external_id")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.Property(x => x.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(x => x.AppealId)
            .HasColumnName("appeal_id")
            .IsRequired();

        builder.Property(x => x.ReviewingOrganization)
            .HasColumnName("review_organization")
            .HasMaxLength(255)
            .IsRequired();

        builder.Property(x => x.ExternalReferenceNumber)
            .HasColumnName("external_reference_number")
            .HasMaxLength(100);

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.RequestedAtUtc)
            .HasColumnName("requested_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.ReviewDueAtUtc)
            .HasColumnName("review_due_at_utc")
            .HasColumnType("datetime(6)");

        builder.Property(x => x.RespondedAtUtc)
            .HasColumnName("responded_at_utc")
            .HasColumnType("datetime(6)");

        builder.Property(x => x.ReviewNotes)
            .HasColumnName("notes")
            .HasColumnType("text");

        builder.Ignore(x => x.CreatedAtUtc);
        builder.Ignore(x => x.UpdatedAtUtc);
        builder.Ignore(x => x.CreatedByUserId);
        builder.Ignore(x => x.UpdatedByUserId);

        builder.HasIndex(x => x.ExternalId)
            .IsUnique();

        builder.HasIndex(x => new { x.TenantId, x.AppealId });
        builder.HasIndex(x => new { x.TenantId, x.Status });

        builder.HasOne<Appeal>()
            .WithMany()
            .HasForeignKey(x => x.AppealId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}