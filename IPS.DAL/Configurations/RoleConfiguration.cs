// file cấu hình entity Role cho Entity Framework Core

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using IPS.DomainEntities.SHTT;

namespace IPS.DomainEntities.Configurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles", "dbo");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(r => r.Name).IsUnique();
            builder.Property(r => r.DisplayName).HasMaxLength(200);
            builder.Property(r => r.Description).HasMaxLength(1000);
            builder.Property(r => r.IsSystem).HasDefaultValue(false);
            builder.Property(r => r.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        }
    }
}
