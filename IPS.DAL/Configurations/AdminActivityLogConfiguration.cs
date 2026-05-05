using System;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

/// <summary>
/// Configuration cho bảng AdminActivityLog
/// </summary>
public partial class AdminActivityLogConfiguration : IEntityTypeConfiguration<AdminActivityLog>
{
    public void Configure(EntityTypeBuilder<AdminActivityLog> entity)
    {
        // Fix: Specify the exact table name to match database
        entity.ToTable("AdminActivityLog");
        
        // Primary Key
        entity.HasKey(e => e.Id);
        entity.Property(e => e.Id).HasColumnName("ID");

        // AdminUserId
        entity.Property(e => e.AdminUserId).HasColumnName("AdminUserID");

        // Action
        entity.Property(e => e.Action)
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(false);

        // EntityName
        entity.Property(e => e.EntityName)
            .IsRequired()
            .HasMaxLength(100);

        // EntityId
        entity.Property(e => e.EntityId).HasColumnName("EntityId");

        // OldValues (JSON)
        entity.Property(e => e.OldValues);

        // NewValues (JSON)
        entity.Property(e => e.NewValues);

        // Description
        entity.Property(e => e.Description)
            .HasMaxLength(500);

        // IpAddress
        entity.Property(e => e.IpAddress)
            .HasMaxLength(50)
            .IsUnicode(false);

        // TimeCreated
        entity.Property(e => e.TimeCreated)
            .HasColumnType("datetime");

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<AdminActivityLog> modelBuilder);
}
