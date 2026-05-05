using System;
using System.Collections.Generic;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

public partial class LoginLogConfiguration : IEntityTypeConfiguration<LoginLog>
{
    public void Configure(EntityTypeBuilder<LoginLog> entity)
    {
        entity.Property(e => e.Id).HasColumnName("ID");
        entity.Property(e => e.BrowserUniqueId)
            .HasMaxLength(100)
            .IsUnicode(false)
            .HasColumnName("BrowserUniqueID");
        entity.Property(e => e.Ip)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("IP");
        entity.Property(e => e.Ipcountry)
            .HasMaxLength(50)
            .IsUnicode(false)
            .HasColumnName("IPCountry");
        entity.Property(e => e.TimeCreated).HasColumnType("datetime");
        entity.Property(e => e.UserAgent).HasMaxLength(2000);
        entity.Property(e => e.UserIpid).HasColumnName("UserIPID");

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<LoginLog> modelBuilder);
}
