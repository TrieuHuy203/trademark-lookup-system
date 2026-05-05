using System;
using System.Collections.Generic;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

public partial class VoucherCodeConfiguration : IEntityTypeConfiguration<VoucherCode>
{
    public void Configure(EntityTypeBuilder<VoucherCode> entity)
    {
        entity.HasKey(e => e.Id).HasName("PK__VoucherC__3214EC2705818C00");

        entity.Property(e => e.Id).HasColumnName("ID");
        entity.Property(e => e.Code)
            .HasMaxLength(50)
            .IsUnicode(false);
        entity.Property(e => e.DiscountValue).HasColumnType("decimal(19, 4)");
        entity.Property(e => e.EndDate).HasColumnType("datetime");
        entity.Property(e => e.StartDate).HasColumnType("datetime");
        entity.Property(e => e.TimeCreated)
            .HasDefaultValueSql("(getdate())")
            .HasColumnType("datetime");

        // Soft-delete mapping
        entity.Property(e => e.IsDeleted)
            .HasDefaultValue(false)
            .HasColumnName("IsDeleted");

        entity.Property(e => e.TimeDeleted)
            .HasColumnType("datetime");

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<VoucherCode> modelBuilder);
}
