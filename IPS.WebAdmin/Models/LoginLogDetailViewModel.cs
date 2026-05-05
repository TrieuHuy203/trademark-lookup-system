using System;

namespace IPS.WebAdmin.Models
{
    public class LoginLogDetailViewModel
    {
        public long Id { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Ip { get; set; } = string.Empty;
        public string? IpCountry { get; set; }
        public byte Source { get; set; }
        public byte DeviceType { get; set; }
        public string UserAgent { get; set; } = string.Empty;
        public string? BrowserUniqueId { get; set; }
        public DateTime TimeCreated { get; set; }
    }
}
