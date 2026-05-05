using System;
using System.Collections.Generic;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

public partial class UserSubscriptionSummaryConfiguration : IEntityTypeConfiguration<UserSubscriptionSummary>
{
    public void Configure(EntityTypeBuilder<UserSubscriptionSummary> entity)
    {
        entity.HasKey(e => new { e.UserId, e.PackageId }).HasName("PK_UserSubscriptionSummaries_1");

        entity.Property(e => e.UserId).HasColumnName("UserID");
        entity.Property(e => e.PackageId).HasColumnName("PackageID");
        entity.Property(e => e.EndDate).HasColumnType("datetime");
        entity.Property(e => e.TimeCreated).HasColumnType("datetime");
        entity.Property(e => e.TimeUpdated).HasColumnType("datetime");

        entity.HasOne(d => d.User).WithMany(p => p.UserSubscriptionSummaries)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_UserSubscriptionSummaries_UserIPSs");

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<UserSubscriptionSummary> modelBuilder);
}
