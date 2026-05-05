using System;
using System.Collections.Generic;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

public partial class BookmarkListConfiguration : IEntityTypeConfiguration<BookmarkList>
{
    public void Configure(EntityTypeBuilder<BookmarkList> entity)
    {
        entity.ToTable(tb => tb.HasTrigger("TR_BookmarkLists_AfterInsert"));

        entity.Property(e => e.Id).HasColumnName("ID");
        entity.Property(e => e.Name).HasMaxLength(100);
        entity.Property(e => e.TimeCreated)
            .HasDefaultValueSql("(getdate())")
            .HasColumnType("datetime");
        entity.Property(e => e.UserId).HasColumnName("UserID");

        entity.HasOne(d => d.User).WithMany(p => p.BookmarkLists)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_BookmarkLists_UserIPSs");

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<BookmarkList> modelBuilder);
}
