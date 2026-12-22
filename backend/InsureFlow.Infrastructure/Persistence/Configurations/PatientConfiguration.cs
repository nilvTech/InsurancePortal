
using InsureFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InsureFlow.Infrastructure.Persistence.Configurations;

public sealed class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("patients");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .HasColumnType("bigint unsigned")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ExternalId)
            .HasColumnName("patient_uuid")
            .HasColumnType("char(36)")
            .IsRequired();

        builder.HasIndex(x => x.ExternalId)
            .IsUnique()
            .HasDatabaseName("uk_patients_patient_uuid");

        builder.Property(x => x.TenantId)
            .HasColumnName("tenant_id")
            .HasColumnType("bigint unsigned")
            .IsRequired();

        builder.Property(x => x.PatientId)
            .HasColumnName("patient_id")
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Mrn)
            .HasColumnName("mrn")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.AccountNumber)
            .HasColumnName("account_number")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.FirstName)
            .HasColumnName("first_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.MiddleName)
            .HasColumnName("middle_name")
            .HasMaxLength(100);

        builder.Property(x => x.LastName)
            .HasColumnName("last_name")
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.PreferredName)
            .HasColumnName("preferred_name")
            .HasMaxLength(100);

        builder.Property(x => x.DateOfBirth)
            .HasColumnName("date_of_birth")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.Gender)
            .HasColumnName("gender")
            .HasColumnType("enum('UNKNOWN','MALE','FEMALE','NON_BINARY','OTHER')")
            .HasConversion<string>()
            .HasDefaultValueSql("'UNKNOWN'");

        builder.Property(x => x.Status)
            .HasColumnName("patient_status")
            .HasColumnType("enum('ACTIVE','INACTIVE','DECEASED','MERGED')")
            .HasConversion<string>()
            .HasDefaultValueSql("'ACTIVE'");

        builder.Property(x => x.RegistrationDate)
            .HasColumnName("registration_date")
            .HasColumnType("date");

        builder.Property(x => x.LastVisitDate)
            .HasColumnName("last_visit_date")
            .HasColumnType("date");

        builder.Property(x => x.PatientClass)
            .HasColumnName("patient_class")
            .HasColumnType("enum('OUTPATIENT','INPATIENT','OBSERVATION','EMERGENCY','OTHER')")
            .HasConversion<string>()
            .HasDefaultValueSql("'OUTPATIENT'");

        builder.Property(x => x.PortalAccess)
            .HasColumnName("portal_access")
            .HasColumnType("enum('DISABLED','ENABLED','PENDING')")
            .HasConversion<string>()
            .HasDefaultValueSql("'DISABLED'");

        builder.Property(x => x.CommunicationConsent)
            .HasColumnName("communication_consent")
            .HasColumnType("enum('PENDING','GRANTED','DECLINED')")
            .HasConversion<string>()
            .HasDefaultValueSql("'PENDING'");

        builder.Property(x => x.PreferredPharmacy)
            .HasColumnName("preferred_pharmacy")
            .HasMaxLength(250);

        builder.Property(x => x.ReferralSource)
            .HasColumnName("referral_source")
            .HasColumnType("enum('PHYSICIAN','HOSPITAL','SELF','INSURANCE','EMPLOYER','OTHER')")
            .HasConversion<string>();

        builder.Property(x => x.FinancialAssistance)
            .HasColumnName("financial_assistance")
            .HasColumnType("enum('NONE','PENDING','APPROVED','DECLINED')")
            .HasConversion<string>()
            .HasDefaultValueSql("'NONE'");

        builder.Property(x => x.Notes)
            .HasColumnName("notes")
            .HasColumnType("text");

        builder.Property(x => x.CreatedAtUtc)
            .HasColumnName("created_at")
            .HasColumnType("datetime(6)");

        builder.Property(x => x.UpdatedAtUtc)
            .HasColumnName("updated_at")
            .HasColumnType("datetime(6)");

        builder.Ignore(x => x.CreatedByUserId);
        builder.Ignore(x => x.UpdatedByUserId);

        // Provider relationship
        builder.Property(x => x.ProviderId)
            .HasColumnName("provider_id")
            .HasColumnType("bigint unsigned");

        builder.HasIndex(x => x.ProviderId)
            .HasDatabaseName("idx_patients_provider_id");

        builder.HasOne(x => x.Provider)
            .WithMany()
            .HasForeignKey(x => x.ProviderId)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_patients_provider_id");

        // Tenant relationship: use the existing TenantId foreign key.
        builder.HasOne(x => x.Tenant)
            .WithMany()
            .HasForeignKey(x => x.TenantId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_patients_tenant_id_1");

        // Unique indexes
        builder.HasIndex(x => new { x.TenantId, x.PatientId })
            .IsUnique()
            .HasDatabaseName("uk_patients_1");

        builder.HasIndex(x => new { x.TenantId, x.Mrn })
            .IsUnique()
            .HasDatabaseName("uk_patients_2");

        builder.HasIndex(x => new { x.TenantId, x.AccountNumber })
            .IsUnique()
            .HasDatabaseName("uk_patients_3");
    }
}
