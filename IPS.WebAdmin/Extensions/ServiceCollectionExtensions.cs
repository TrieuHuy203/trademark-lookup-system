// [windsurf]: File chứa các extension method để cấu hình dịch vụ
using IPS.DAL.Repositories;
using IPS.DomainEntities;
using IPS.DomainEntities.SHTT;
using IPS.BusinessService.Services;
using IPS.BusinessService.Interfaces;
using IPS.DomainEntities.Security;
using IPS.WebAdmin.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace IPS.WebAdmin.Extensions
{
    /// <summary>
    /// [windsurf]: Class chứa các phương thức mở rộng cho việc cấu hình dịch vụ
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// [windsurf]: Đăng ký các dịch vụ cơ bản
        /// </summary>
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // [windsurf]: Đăng ký HttpContextAccessor
            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            // [windsurf]: Đăng ký DbContext cùng interceptor để set SESSION_CONTEXT (CurrentUserId, CurrentUserIp)
            // Register interceptor first
            services.AddSingleton<IPS.WebAdmin.Infrastructure.DbSessionContextInterceptor>();

            services.AddDbContext<ShttContext>((serviceProvider, options) =>
            {
                var interceptor = serviceProvider.GetRequiredService<IPS.WebAdmin.Infrastructure.DbSessionContextInterceptor>();
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"))
                       .AddInterceptors(interceptor);
            });

            // Register LogUser service (BusinessService implementation)
           

            // [windsurf]: Đăng ký các repository và service
            RegisterRepositories(services);
            RegisterServices(services);

            // [windsurf]: Thêm Cors
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                            .AllowAnyMethod()
                            .AllowAnyHeader();
                });
            });

            // [windsurf]: Thêm dịch vụ caching
            services.AddMemoryCache();

            // [windsurf]: Đăng ký authorization policies dựa trên enum permissions
            services.AddAuthorization(options =>
            {
                foreach (var name in AppPermissionExtensions.GetAllNames())
                {
                    var policyName = $"Permission:{name}";
                    options.AddPolicy(policyName, policy => policy.Requirements.Add(new PermissionRequirement(name)));
                }
            });

            // Đăng ký handler cho PermissionRequirement
            // PermissionHandler phụ thuộc vào IPermissionService (scoped),
            // do đó handler phải được đăng ký là scoped/transient, không phải singleton.
            services.AddScoped<IAuthorizationHandler, PermissionHandler>();

            return services;
        }

        /// <summary>
        /// [windsurf]: Đăng ký các repository
        /// </summary>
        private static void RegisterRepositories(IServiceCollection services)
        {
            // [windsurf]: Đăng ký các repository
            services.AddScoped<UserRepository, UserRepository>();
            services.AddScoped<PermissionRepository, PermissionRepository>();
            services.AddScoped<IUserPermissionRepository, UserPermissionRepository>();
            services.AddScoped<UserTransactionRepository, UserTransactionRepository>();
            services.AddScoped<RoleRepository, RoleRepository>();
            services.AddScoped<UserSubscriptionRepository, UserSubscriptionRepository>();
            services.AddScoped<UserSubscriptionSummaryRepository, UserSubscriptionSummaryRepository>();
            services.AddScoped<VoucherCodeRepository, VoucherCodeRepository>();
            services.AddScoped<TrademarkSearchLogRepository, TrademarkSearchLogRepository>();
           
            services.AddScoped<PackageSearchQuotaRepository, PackageSearchQuotaRepository>();
            services.AddScoped<NhanHieuUserNoteRepository, NhanHieuUserNoteRepository>();
            services.AddScoped<BookmarkListRepository, BookmarkListRepository>();
            services.AddScoped<NhanhieuBookmarkRepository, NhanhieuBookmarkRepository>();
            services.AddScoped<NhanHieuRepository, NhanHieuRepository>();
            // UserRole repository
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            // RolePermissions repository
            services.AddScoped<IRolePermissionsRepository, RolePermissionsRepository>();
            // LogUser repository
  
        }

        /// <summary>
        /// [windsurf]: Đăng ký các service
        /// </summary>
        private static void RegisterServices(IServiceCollection services)
        {
            // [windsurf]: Đăng ký các service
            // Register IUserService with factory to inject logging service
            services.AddScoped<IUserService>(provider =>
                new UserService(
                    provider.GetRequiredService<UserRepository>(),
                    provider.GetRequiredService<IAdminActivityLogService>()
                )
            );
            // Also register concrete UserService type because some controllers request it directly
            services.AddScoped<UserService>(provider =>
                new UserService(
                    provider.GetRequiredService<UserRepository>(),
                    provider.GetRequiredService<IAdminActivityLogService>()
                )
            );
            // PasswordHasher để băm mật khẩu ở layer WebAdmin (controller)
            services.AddScoped<IPasswordHasher<UserIpss>, PasswordHasher<UserIpss>>();
            services.AddScoped<UserTransactionService, UserTransactionService>();
            services.AddScoped<UserSubscriptionService, UserSubscriptionService>();
            services.AddScoped<UserSubscriptionSummaryService, UserSubscriptionSummaryService>();
            services.AddScoped<VoucherCodeService, VoucherCodeService>();
            services.AddScoped<TrademarkSearchLogService, TrademarkSearchLogService>();   
            services.AddScoped<IPackageSearchQuotaService, PackageSearchQuotaService>();
            services.AddScoped<PackageSearchQuotaService, PackageSearchQuotaService>();
            services.AddScoped<IPS.BusinessService.Interfaces.IPackagePriceService, IPS.BusinessService.Services.PackagePriceService>();
            services.AddScoped<IPS.BusinessService.Services.PackagePriceService, IPS.BusinessService.Services.PackagePriceService>();
            services.AddScoped<IPS.BusinessService.Interfaces.IPackageService, IPS.BusinessService.Services.PackageService>();
            services.AddScoped<IPS.BusinessService.Services.PackageService, IPS.BusinessService.Services.PackageService>();
            services.AddScoped<NhanHieuUserNoteService, NhanHieuUserNoteService>();
            services.AddScoped<BookmarkListService, BookmarkListService>();
            services.AddScoped<NhanhieuBookmarkService, NhanhieuBookmarkService>();
            services.AddScoped<NhanHieuService, NhanHieuService>();
                // Role service
                services.AddScoped<IRoleService, RoleService>();
            // Permission service
            services.AddScoped<IPermissionService, PermissionService>();
            // UserPermission service
            services.AddScoped<IPS.BusinessService.Interfaces.IUserPermissionService, IPS.BusinessService.Services.UserPermissionService>();
            // UserRole service
            services.AddScoped<IUserRoleService, UserRoleService>();
            // RolePermissions service
            services.AddScoped<IRolePermissionsService, RolePermissionsService>();
            // AdminActivityLog service - PHẢI đăng ký trước UserService vì UserService phụ thuộc vào nó
            services.AddScoped<IAdminActivityLogService, AdminActivityLogService>();
            // LoginLog service
            services.AddScoped<ILoginLogService, LoginLogService>();
        }
    }
}
