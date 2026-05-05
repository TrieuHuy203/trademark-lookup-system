using System;
using System.Collections.Generic;
using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;

namespace IPS.DomainEntities;

public partial class ShttContext : DbContext
{
    public ShttContext(DbContextOptions<ShttContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ActivityLog> ActivityLogs { get; set; }

    public virtual DbSet<AdminActivityLog> AdminActivityLogs { get; set; }

    public virtual DbSet<BookmarkList> BookmarkLists { get; set; }

    public virtual DbSet<LoginLog> LoginLogs { get; set; }

    public virtual DbSet<NhanHieu> NhanHieus { get; set; }

    public virtual DbSet<NhanHieuUserNote> NhanHieuUserNotes { get; set; }

    public virtual DbSet<NhanhieuBookmark> NhanhieuBookmarks { get; set; }

    public virtual DbSet<TrademarkSearchLog> TrademarkSearchLogs { get; set; }

   

    public virtual DbSet<UserIpss> UserIpsses { get; set; }

    public virtual DbSet<UserSubscription> UserSubscriptions { get; set; }

    public virtual DbSet<UserSubscriptionDetail> UserSubscriptionDetails { get; set; }

    public virtual DbSet<UserSubscriptionSummary> UserSubscriptionSummaries { get; set; }

    public virtual DbSet<UserTransaction> UserTransactions { get; set; }

    public virtual DbSet<VoucherCode> VoucherCodes { get; set; }
    
    
    public virtual DbSet<IPS.DomainEntities.SHTT.Package> Packages { get; set; }

    public virtual DbSet<IPS.DomainEntities.SHTT.PackageFeature> PackageFeatures { get; set; }

    public virtual DbSet<IPS.DomainEntities.SHTT.PackagePrice> PackagePrices { get; set; }
    
    public virtual DbSet<IPS.DomainEntities.SHTT.PackageSearchQuota> PackageSearchQuotas { get; set; }
    
    public virtual DbSet<IPS.DomainEntities.SHTT.Permission> Permissions { get; set; }

    public virtual DbSet<IPS.DomainEntities.SHTT.Role> Roles { get; set; }

    public virtual DbSet<IPS.DomainEntities.SHTT.RolePermission> RolePermissions { get; set; }

    public virtual DbSet<IPS.DomainEntities.SHTT.UserRole> UserRoles { get; set; }

    public virtual DbSet<IPS.DomainEntities.SHTT.UserPermission> UserPermissions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new Configurations.ActivityLogConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.AdminActivityLogConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.BookmarkListConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.LoginLogConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.NhanHieuConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.NhanHieuUserNoteConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.NhanhieuBookmarkConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.TrademarkSearchLogConfiguration());
       

        modelBuilder.ApplyConfiguration(new Configurations.UserIpssConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.UserSubscriptionConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.UserSubscriptionDetailConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.UserSubscriptionSummaryConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.UserTransactionConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.VoucherCodeConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.PackageConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.PackageFeatureConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.PackagePriceConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.PackageSearchQuotaConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.PermissionConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.RoleConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.RolePermissionConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.UserRoleConfiguration());

        modelBuilder.ApplyConfiguration(new Configurations.UserPermissionConfiguration());

      

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
