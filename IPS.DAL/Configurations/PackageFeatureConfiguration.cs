using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IPS.DomainEntities.SHTT;

namespace IPS.DomainEntities.Configurations
{
    public partial class PackageFeatureConfiguration : IEntityTypeConfiguration<PackageFeature>
    {
        public void Configure(EntityTypeBuilder<PackageFeature> entity)
        {
            entity.ToTable("PackageFeatures");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id).HasColumnName("Id");
            entity.Property(e => e.PackageId).IsRequired();
            entity.Property(e => e.FeatureKey).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Title).HasMaxLength(300).IsRequired();
            entity.Property(e => e.IsIncluded).HasDefaultValue(true);
            entity.Property(e => e.SortOrder).HasDefaultValue(0);

            entity.HasIndex(e => new { e.PackageId, e.FeatureKey }).HasDatabaseName("IX_PackageFeatures_PackageId_FeatureKey");

            entity.HasOne(e => e.Package).WithMany(p => p.PackageFeatures).HasForeignKey(e => e.PackageId).HasConstraintName("FK_PackageFeatures_Packages");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<PackageFeature> modelBuilder);
    }
}
