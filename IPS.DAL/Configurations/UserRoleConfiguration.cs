// file Mục đích: cấu hình DB cho UserRole. Nội dung chính: mapping UserId/RoleId, indexes, và FK với UserIpss/Roles.

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IPS.DomainEntities.SHTT;

namespace IPS.DomainEntities.Configurations
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.ToTable("UserRoles", "dbo");
            builder.HasKey(ur => new { ur.UserId, ur.RoleId });

            builder.Property(ur => ur.AssignedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            builder.HasOne(ur => ur.Role)
                   .WithMany(r => r.UserRoles)
                   .HasForeignKey(ur => ur.RoleId);

           
        }
    }
}
