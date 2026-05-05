using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IPS.DomainEntities.SHTT;

namespace IPS.DomainEntities.Configurations
{
    public partial class PackagePriceConfiguration : IEntityTypeConfiguration<PackagePrice>
    {
        public void Configure(EntityTypeBuilder<PackagePrice> entity)
        {
            entity.ToTable("PackagePrices");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.PackageId).IsRequired();
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(e => e.Currency).HasMaxLength(10).HasDefaultValue("VND");
            entity.Property(e => e.BillingPeriod).HasMaxLength(50).IsRequired();
            entity.Property(e => e.DurationDays);
            entity.Property(e => e.EffectiveFrom).HasColumnType("datetime");
            entity.Property(e => e.EffectiveTo).HasColumnType("datetime");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasIndex(e => new { e.PackageId, e.IsActive }).HasDatabaseName("IX_PackagePrices_PackageId_IsActive");
            entity.HasIndex(e => new { e.PackageId, e.EffectiveFrom }).IsUnique().HasDatabaseName("UQ_PackagePrices_PackageId_EffectiveFrom");

            entity.HasOne(e => e.Package).WithMany(p => p.PackagePrices).HasForeignKey(e => e.PackageId).HasConstraintName("FK_PackagePrices_Packages");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<PackagePrice> modelBuilder);
    }
}
