// [windsurf]: File chứa các extension method để cấu hình xác thực

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;

namespace IPS.WebAdmin.Extensions
{
    /// <summary>
    /// [windsurf]: Class chứa các phương thức mở rộng cho việc cấu hình xác thực
    /// </summary>
    public static class AuthenticationExtensions
    {
        /// <summary>
        /// [windsurf]: Cấu hình xác thực với Google và Cookie
        /// </summary>
        public static IServiceCollection AddApplicationAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var authBuilder = services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                // [windsurf]: Thay đổi DefaultChallengeScheme thành Cookie thay vì Google
                options.DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            })
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
            });

            // Register Google OAuth only when configuration is provided to avoid
            // OAuthOptions.Validate() failing when ClientId/ClientSecret are missing.
            var googleClientId = configuration["Authentication:Google:ClientId"];
            var googleClientSecret = configuration["Authentication:Google:ClientSecret"];
            if (!string.IsNullOrWhiteSpace(googleClientId) && !string.IsNullOrWhiteSpace(googleClientSecret))
            {
                authBuilder.AddGoogle(options =>
                {
                    options.ClientId = googleClientId;
                    options.ClientSecret = googleClientSecret;

                    // [windsurf]: Thêm các scope để lấy thông tin cơ bản và ảnh đại diện từ Google
                    options.Scope.Add("profile");
                    options.Scope.Add("email");

                    // [windsurf]: Map thông tin người dùng từ Google vào Claims
                    options.ClaimActions.MapJsonKey("picture", "picture", "url");
                });
            }

            // [windsurf]: Cấu hình yêu cầu xác thực mặc định cho tất cả các trang
            services.AddAuthorization(options =>
            {
                options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
            });

            return services;
        }
    }
}
