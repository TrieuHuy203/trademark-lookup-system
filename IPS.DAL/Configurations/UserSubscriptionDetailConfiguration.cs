using System;
using System.Collections.Generic;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

public partial class UserSubscriptionDetailConfiguration : IEntityTypeConfiguration<UserSubscriptionDetail>
{
    public void Configure(EntityTypeBuilder<UserSubscriptionDetail> entity)
    {
        entity.HasKey(e => new { e.UserSubscriptionId, e.RefId });

        entity.Property(e => e.UserSubscriptionId).HasColumnName("UserSubscriptionID");
        entity.Property(e => e.RefId)
            .HasComment("phan biet giua loai dang ky theo doi nhan hieu (ref vao NhanHieuTienTrinhNotifications.AutoNumber) vs dang ky goi thanh vien (UserSubscriptions.PackageID)")
            .HasColumnName("RefID");
        entity.Property(e => e.AutoNumber).ValueGeneratedOnAdd();
        entity.Property(e => e.NhanHieuSoDon).HasMaxLength(20);
        entity.Property(e => e.Price).HasColumnType("decimal(19, 4)");

        entity.HasOne(d => d.UserSubscription).WithMany(p => p.UserSubscriptionDetails)
            .HasForeignKey(d => d.UserSubscriptionId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_UserSubscriptionDetails_UserSubscriptions");

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<UserSubscriptionDetail> modelBuilder);
}
