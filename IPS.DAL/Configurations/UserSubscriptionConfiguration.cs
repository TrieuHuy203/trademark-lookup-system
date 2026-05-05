using System;
using System.Collections.Generic;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

public partial class UserSubscriptionConfiguration : IEntityTypeConfiguration<UserSubscription>
{
    public void Configure(EntityTypeBuilder<UserSubscription> entity)
    {
        entity.HasKey(e => e.Id).HasName("PK_Subscriptions");

        entity.Property(e => e.Id).HasColumnName("ID");
        entity.Property(e => e.DiscountAmount).HasColumnType("decimal(19, 4)");
        entity.Property(e => e.EndDate).HasColumnType("datetime");
        entity.Property(e => e.Guid)
            .HasDefaultValueSql("(newid())")
            .HasColumnName("GUID");
        entity.Property(e => e.HistoryLogs).HasMaxLength(500);
        entity.Property(e => e.NumberOfSharedUsers).HasDefaultValue((byte)1);
        entity.Property(e => e.PackageId).HasColumnName("PackageID");
        entity.Property(e => e.PaymentRefId)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("PaymentRefID");
        entity.Property(e => e.StartDate).HasColumnType("datetime");
        entity.Property(e => e.TimeActived).HasColumnType("datetime");
        entity.Property(e => e.TimeCancelled).HasColumnType("datetime");
        entity.Property(e => e.TimeCreateNotificationPaid).HasColumnType("datetime");
        entity.Property(e => e.TimeCreated).HasColumnType("datetime");
        entity.Property(e => e.TimePayment).HasColumnType("datetime");
        entity.Property(e => e.TimeTrackFbPixel).HasColumnType("datetime");
        entity.Property(e => e.TotalAmount).HasColumnType("decimal(19, 4)");
        entity.Property(e => e.TotalAmountOriginal).HasColumnType("decimal(19, 4)");
        entity.Property(e => e.UserId).HasColumnName("UserID");
        entity.Property(e => e.VoucherCodeId).HasColumnName("VoucherCodeID");
        entity.Property(e => e.VoucherDiscountAmount).HasColumnType("decimal(19, 4)");

        entity.HasOne(d => d.User).WithMany(p => p.UserSubscriptions)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_Subscriptions_UserIPSs");

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<UserSubscription> modelBuilder);
}
