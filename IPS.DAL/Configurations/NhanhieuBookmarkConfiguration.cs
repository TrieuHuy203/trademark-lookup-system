using System;
using System.Collections.Generic;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

public partial class NhanhieuBookmarkConfiguration : IEntityTypeConfiguration<NhanhieuBookmark>
{
    public void Configure(EntityTypeBuilder<NhanhieuBookmark> entity)
    {
        entity.HasKey(e => new { e.ListId, e.SoDon });

        entity.Property(e => e.ListId).HasColumnName("ListID");
        entity.Property(e => e.SoDon).HasMaxLength(20);
        entity.Property(e => e.TimeCreated)
            .HasDefaultValueSql("(getdate())")
            .HasColumnType("datetime");

        entity.HasOne(d => d.List).WithMany(p => p.NhanhieuBookmarks)
            .HasForeignKey(d => d.ListId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_NhanhieuBookmarks_BookmarkLists");

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<NhanhieuBookmark> modelBuilder);
}
