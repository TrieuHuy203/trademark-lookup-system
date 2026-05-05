using System;

namespace IPS.WebAdmin.Models
{
    public class LoginLogListItem
    {
        public long Id { get; set; }
        public int UserId { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Ip { get; set; }
        public string IpCountry { get; set; }
        public byte Source { get; set; }
        public byte DeviceType { get; set; }
        public string UserAgent { get; set; }
        public string BrowserUniqueId { get; set; }
        public DateTime TimeCreated { get; set; }
    }
}
