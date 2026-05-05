using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IPS.DomainEntities.SHTT;

namespace IPS.DomainEntities.Configurations
{
    public partial class PackageConfiguration : IEntityTypeConfiguration<Package>
    {
        public void Configure(EntityTypeBuilder<Package> entity)
        {
            entity.ToTable("Packages");
            entity.HasKey(e => e.ID).HasName("PK_Packages");

            entity.Property(e => e.ID).HasColumnName("ID").ValueGeneratedOnAdd();
            entity.Property(e => e.Name).HasMaxLength(50).IsRequired();
            entity.Property(e => e.DescriptionJson).HasMaxLength(2000).IsRequired();
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            entity.Property(e => e.DurationDays);
            entity.Property(e => e.Status).HasColumnType("tinyint");
            entity.Property(e => e.TimeCreated).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.HistoryLogs).HasMaxLength(1000);
            entity.Property(e => e.Type).HasColumnType("tinyint");
            entity.Property(e => e.ConfigsJson).HasColumnType("nvarchar(max)").IsRequired();
            entity.Property(e => e.Priority).HasColumnType("smallint");

            OnConfigurePartial(entity);
        }

        partial void OnConfigurePartial(EntityTypeBuilder<Package> modelBuilder);
    }
}
