using System;
using System.Collections.Generic;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

public partial class UserTransactionConfiguration : IEntityTypeConfiguration<UserTransaction>
{
    public void Configure(EntityTypeBuilder<UserTransaction> entity)
    {
        entity.Property(e => e.Id).HasColumnName("ID");
        entity.Property(e => e.Amount).HasColumnType("decimal(19, 4)");
        entity.Property(e => e.AmountAfter).HasColumnType("decimal(19, 4)");
        entity.Property(e => e.AmountBefore).HasColumnType("decimal(19, 4)");
        entity.Property(e => e.ExtraData)
            .HasMaxLength(50)
            .IsUnicode(false);
        entity.Property(e => e.RefId).HasColumnName("RefID");
        entity.Property(e => e.TimeCreated).HasColumnType("datetime");
        entity.Property(e => e.UserId).HasColumnName("UserID");

        entity.HasOne(d => d.User).WithMany(p => p.UserTransactions)
            .HasForeignKey(d => d.UserId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .HasConstraintName("FK_UserTransactions_UserIPSs");

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<UserTransaction> modelBuilder);
}
