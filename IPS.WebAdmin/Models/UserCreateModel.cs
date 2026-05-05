using System.ComponentModel.DataAnnotations;

namespace IPS.WebAdmin.Models
{
    public class UserCreateModel
    {
        [Required, EmailAddress, StringLength(50)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Compare("Password", ErrorMessage = "Mật khẩu không khớp")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        public short? DeviceLimit { get; set; }

        // Advanced / optional fields
        public int? LimitBookmarkList { get; set; }
        public int? LimitNhanHieusInBookmarkList { get; set; }
        public int? LimitNhanHieuTienTrinhNotification { get; set; }
        public decimal? Balance { get; set; }
        public bool IsVerifiedEmail { get; set; }

        // File upload (optional) - requires handling in controller
        public Microsoft.AspNetCore.Http.IFormFile? LogoCompanyPhotoFile { get; set; }
    }
}
