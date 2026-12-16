
using InsureFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsureFlow.Infrastructure.Persistence.Configurations;

public sealed class AppealConfiguration
    : IEntityTypeConfiguration<Appeal>
{
    public void Configure(EntityTypeBuilder<Appeal> builder)
    {
        builder.ToTable("appeals");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ExternalId)
            .HasColumnName("appeal_guid")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.HasIndex(x => x.ExternalId)
            .IsUnique();

        builder.Property(x => x.TenantId)
            .HasColumnName("tenant_id")
            .IsRequired();

        builder.Property(x => x.DenialId)
            .HasColumnName("denial_id")
            .IsRequired();

        builder.Property(x => x.ClaimId)
            .HasColumnName("claim_id")
            .IsRequired();

        builder.Property(x => x.PatientId)
            .HasColumnName("patient_id")
            .IsRequired();

        builder.Property(x => x.PayerId)
            .HasColumnName("payer_id")
            .IsRequired();

        builder.Property(x => x.AppealNumber)
            .HasColumnName("appeal_number")
            .HasMaxLength(60)
            .IsRequired();

        builder.Property(x => x.AppealLevel)
            .HasColumnName("appeal_level")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.AppealReason)
            .HasColumnName("reason")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.AppealNotes)
            .HasColumnName("rationale")
            .HasColumnType("text");

        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(x => x.AppealDeadlineUtc)
            .HasColumnName("deadline")
            .HasColumnType("date");

        builder.Property(x => x.SubmittedAtUtc)
            .HasColumnName("submission_date")
            .HasColumnType("date");

        builder.Ignore(x => x.WithdrawnAtUtc);

        builder.Property(x => x.Decision)
            .HasColumnName("decision")
            .HasMaxLength(30);

        builder.Property(x => x.DecisionNotes)
            .HasColumnName("decision_reason")
            .HasMaxLength(1000);

        builder.Property(x => x.DecisionAtUtc)
            .HasColumnName("decision_date")
            .HasColumnType("date");

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at")
            .HasColumnType("datetime(6)")
            .IsRequired();

        builder.Property(x => x.UpdatedAtUtc)
            .HasColumnName("updated_at")
            .HasColumnType("datetime(6)")
            .IsRequired();

        builder.Ignore(x => x.CreatedByUserId);
        builder.Ignore(x => x.UpdatedByUserId);

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.AppealNumber
        }).IsUnique();

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.DenialId
        });

        builder.HasIndex(x => new
        {
            x.TenantId,
            x.Status
        });

        builder.HasOne<Denial>()
            .WithMany()
            .HasForeignKey(x => x.DenialId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Claim>()
            .WithMany()
            .HasForeignKey(x => x.ClaimId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Patient>()
            .WithMany()
            .HasForeignKey(x => x.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Payer>()
            .WithMany()
            .HasForeignKey(x => x.PayerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
