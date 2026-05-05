using System;
using System.Collections.Generic;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

public partial class ActivityLogConfiguration : IEntityTypeConfiguration<ActivityLog>
{
    public void Configure(EntityTypeBuilder<ActivityLog> entity)
    {
        entity.Property(e => e.Id).HasColumnName("ID");
        entity.Property(e => e.BrowseUniqueId)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("BrowseUniqueID");
        entity.Property(e => e.Ip)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("IP");
        entity.Property(e => e.Ipcountry)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("IPCountry");
        entity.Property(e => e.Key1).HasMaxLength(500);
        entity.Property(e => e.Key2).HasMaxLength(500);
        entity.Property(e => e.Key3).HasMaxLength(500);
        entity.Property(e => e.Key4).HasMaxLength(500);
        entity.Property(e => e.Key6).HasMaxLength(500);
        entity.Property(e => e.Key7).HasMaxLength(500);
        entity.Property(e => e.Name)
            .HasMaxLength(50)
            .IsUnicode(false);
        entity.Property(e => e.PageTitle).HasMaxLength(500);
        entity.Property(e => e.QueryString).HasMaxLength(500);
        entity.Property(e => e.Referer).HasMaxLength(500);
        entity.Property(e => e.TimeCreated).HasColumnType("datetime");
        entity.Property(e => e.UserAgent).HasMaxLength(500);
        entity.Property(e => e.UserIpsid).HasColumnName("UserIPSID");
        entity.Property(e => e.WebSessionId)
            .HasMaxLength(100)
            .HasColumnName("WebSessionID");

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<ActivityLog> modelBuilder);
}
