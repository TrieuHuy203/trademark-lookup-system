using System;
using System.Collections.Generic;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

public partial class UserIpssConfiguration : IEntityTypeConfiguration<UserIpss>
{
    public void Configure(EntityTypeBuilder<UserIpss> entity)
    {
        entity.ToTable("UserIPSs");

        entity.Property(e => e.Id).HasColumnName("ID");
        entity.Property(e => e.Balance).HasColumnType("decimal(19, 4)");
        entity.Property(e => e.BrowerUniqueIdFromRegister)
            .HasMaxLength(50)
            .IsUnicode(false);
        entity.Property(e => e.Email).HasMaxLength(50);
        entity.Property(e => e.FirstName).HasMaxLength(50);
        entity.Property(e => e.LastName).HasMaxLength(50);
        entity.Property(e => e.LogoCompanyPhoto).HasMaxLength(200);
        entity.Property(e => e.Password).HasMaxLength(100);
        entity.Property(e => e.RegisterGacampaign)
            .HasMaxLength(500)
            .HasColumnName("Register_GACampaign");
        entity.Property(e => e.RegisterGacontent)
            .HasMaxLength(500)
            .HasColumnName("Register_GAContent");
        entity.Property(e => e.RegisterGamedium)
            .HasMaxLength(500)
            .HasColumnName("Register_GAMedium");
        entity.Property(e => e.RegisterGasource)
            .HasMaxLength(500)
            .HasColumnName("Register_GASource");
        entity.Property(e => e.RegisterGaterm)
            .HasMaxLength(500)
            .HasColumnName("Register_GATerm");
        entity.Property(e => e.RegisterRef)
            .HasMaxLength(500)
            .HasColumnName("Register_Ref");
        entity.Property(e => e.TimeCreated)
            .HasDefaultValueSql("(getdate())")
            .HasColumnType("datetime");
        entity.Property(e => e.TimeFirstBookmark).HasColumnType("datetime");
        entity.Property(e => e.TimeFirstCreateNhanHieuNotification).HasColumnType("datetime");
        entity.Property(e => e.TimeFirstUploadPhoto).HasColumnType("datetime");
        entity.Property(e => e.TimeLastChangePassword).HasColumnType("datetime");
        entity.Property(e => e.TimeLastCheckSummaryOneMonthForNhanHieuNotification).HasColumnType("datetime");
        entity.Property(e => e.TimeLastLogin).HasColumnType("datetime");
        entity.Property(e => e.TimeLastReadNotificationList).HasColumnType("datetime");
        entity.Property(e => e.TimeLastSendResetPasswordEmail).HasColumnType("datetime");
        entity.Property(e => e.TimeLastSendVerifyEmail).HasColumnType("datetime");
        entity.Property(e => e.TimeLastVerifyResetPasswordFromEmail).HasColumnType("datetime");
        entity.Property(e => e.TimeRegistrationNhanHieuTienTrinhNotification).HasColumnType("datetime");
        entity.Property(e => e.TimeVerifiedEmail).HasColumnType("datetime");

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<UserIpss> modelBuilder);
}
