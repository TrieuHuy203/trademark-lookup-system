using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IPS.DomainEntities.SHTT;

namespace IPS.DomainEntities.Configurations
{
    public class UserPermissionConfiguration : IEntityTypeConfiguration<UserPermission>
    {
        public void Configure(EntityTypeBuilder<UserPermission> builder)
        {
            builder.ToTable("UserPermissions", "dbo");
            // Add trigger metadata so EF Core switches to trigger-safe DML behavior.
            builder.ToTable(tb => tb.HasTrigger("UserPermissions_Trigger"));
            builder.HasKey(up => new { up.UserId, up.PermissionId });

            builder.Property(up => up.IsAllowed).IsRequired();
            builder.Property(up => up.AssignedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            builder.HasOne(up => up.Permission)
                   .WithMany(p => p.UserPermissions)
                   .HasForeignKey(up => up.PermissionId);

            // FK to UserIpss exists in DB; navigation optional
        }
    }
}
