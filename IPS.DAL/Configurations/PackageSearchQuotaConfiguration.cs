using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IPS.DomainEntities.SHTT;

namespace IPS.DomainEntities.Configurations
{
    public partial class PackageSearchQuotaConfiguration : IEntityTypeConfiguration<PackageSearchQuota>
    {
        public void Configure(EntityTypeBuilder<PackageSearchQuota> entity)
        {
            entity.ToTable("PackageSearchQuota");

            entity.HasKey(e => e.PackageId).HasName("PK_PackageSearchQuota");

            entity.Property(e => e.PackageId).HasColumnName("PackageId");
            entity.Property(e => e.LimitPerDay);
            entity.Property(e => e.PeriodDays);
            entity.Property(e => e.ExpiresAt).HasColumnType("datetime2");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            // Foreign key to Packages table (Package entity may or may not include navigation)
            entity.HasOne(e => e.Package)
                  .WithMany()
                  .HasForeignKey(e => e.PackageId)
                  .OnDelete(DeleteBehavior.Cascade)
                  .HasConstraintName("FK_PackageSearchQuota_Packages");

            entity.HasIndex(e => e.ExpiresAt).HasDatabaseName("IX_PackageSearchQuota_ExpiresAt");
            entity.HasIndex(e => e.IsActive).HasDatabaseName("IX_PackageSearchQuota_IsActive");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<PackageSearchQuota> modelBuilder);
    }
}
