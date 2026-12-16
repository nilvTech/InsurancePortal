
using InsureFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsureFlow.Infrastructure.Persistence.Configurations;

public sealed class DenialPayerResponseConfiguration
    : IEntityTypeConfiguration<DenialPayerResponse>
{
    public void Configure(EntityTypeBuilder<DenialPayerResponse> builder)
    {
        builder.ToTable("denial_payer_responses");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id");

        builder.Ignore(x => x.ExternalId);
        builder.Ignore(x => x.ResponseType);
        builder.Ignore(x => x.ReceivedByUserId);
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

        builder.Property(x => x.ResponseCode)
            .HasColumnName("response_code")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.ResponseMessage)
            .HasColumnName("response_text")
            .HasMaxLength(1000)
            .IsRequired();

        builder.Property(x => x.PayerReferenceNumber)
            .HasColumnName("payer_reference")
            .HasMaxLength(100);

        builder.Property(x => x.ResponseDateUtc)
            .HasColumnName("received_at")
            .HasColumnType("datetime(6)")
            .IsRequired();

        builder.HasOne<Denial>()
            .WithMany()
            .HasForeignKey(x => x.DenialId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Tenant>()
            .WithMany()
            .HasForeignKey(x => x.TenantId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.TenantId, x.DenialId });
        builder.HasIndex(x => new { x.DenialId, x.ResponseDateUtc });
    }
}
