using System;
using System.Collections.Generic;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

public partial class TrademarkSearchLogConfiguration : IEntityTypeConfiguration<TrademarkSearchLog>
{
    public void Configure(EntityTypeBuilder<TrademarkSearchLog> entity)
    {
        entity.HasIndex(e => e.TimeCreated, "IDX_TrademarkSearchLogs_TimeCreated");

        entity.HasIndex(e => e.UserIpsid, "IDX_TrademarkSearchLogs_UserIPSID");

        entity.Property(e => e.Id).HasColumnName("ID");
        entity.Property(e => e.BrowserUniqueId)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("BrowserUniqueID");
        entity.Property(e => e.Ip)
            .HasMaxLength(100)
            .IsUnicode(false)
            .HasColumnName("IP");
        entity.Property(e => e.Ipcountry)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("IPCountry");
        entity.Property(e => e.TimeCreated).HasColumnType("datetime");
        entity.Property(e => e.UserAgent).HasMaxLength(1000);
        entity.Property(e => e.UserIpsid).HasColumnName("UserIPSID");

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<TrademarkSearchLog> modelBuilder);
}
