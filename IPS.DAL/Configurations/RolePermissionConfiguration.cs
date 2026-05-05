//   file cấu hình , Mục đích: cấu hình cho bảng liên kết Role-Permission. 

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IPS.DomainEntities.SHTT;

namespace IPS.DomainEntities.Configurations
{
    public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
    {
        public void Configure(EntityTypeBuilder<RolePermission> builder)
        {
            builder.ToTable("RolePermissions", "dbo");
            builder.HasKey(rp => new { rp.RoleId, rp.PermissionId });

            builder.HasOne(rp => rp.Role)
                   .WithMany(r => r.RolePermissions)
                   .HasForeignKey(rp => rp.RoleId);

            builder.HasOne(rp => rp.Permission)
                   .WithMany(p => p.RolePermissions)
                   .HasForeignKey(rp => rp.PermissionId);

                 // Audit fields mapping
                 builder.Property(rp => rp.CreatedAt)
                     .HasColumnName("CreatedAt")
                     .HasColumnType("datetime2")
                     .IsRequired();

                 builder.Property(rp => rp.UpdatedAt)
                     .HasColumnName("UpdatedAt")
                     .HasColumnType("datetime2")
                     .IsRequired(false);

                 // Map AssignedBy as the foreign key to UserIpss.Id (optional)
                 builder.Property(rp => rp.AssignedBy)
                     .HasColumnName("AssignedBy")
                     .IsRequired(false);

                 builder.HasOne(rp => rp.AssignedByUser)
                     .WithMany()
                     .HasForeignKey(rp => rp.AssignedBy)
                     .OnDelete(DeleteBehavior.Restrict)
                     .IsRequired(false);
        }
    }
}
