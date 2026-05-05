using System;
using System.Collections.Generic;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

public partial class NhanHieuUserNoteConfiguration : IEntityTypeConfiguration<NhanHieuUserNote>
{
    public void Configure(EntityTypeBuilder<NhanHieuUserNote> entity)
    {
        entity.HasKey(e => new { e.UserId, e.NhanHieuSoDon });

        entity.Property(e => e.UserId).HasColumnName("UserID");
        entity.Property(e => e.NhanHieuSoDon).HasMaxLength(20);
        entity.Property(e => e.AutoNumber).ValueGeneratedOnAdd();
        entity.Property(e => e.TimeCreated).HasColumnType("datetime");
        entity.Property(e => e.TimeUpdated).HasColumnType("datetime");

        entity.HasOne(d => d.User).WithMany(p => p.NhanHieuUserNotes)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_NhanHieuUserNotes_UserIPSs");

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<NhanHieuUserNote> modelBuilder);
}
