using System;
using IPS.WebAdmin.Models;

namespace IPS.WebAdmin.Models
{
    public class LoginLogSearchFilter : SearchFilter
    {
        public int? UserId { get; set; }
        public string Email { get; set; }
        public string Ip { get; set; }
        public byte? Source { get; set; }
        public byte? DeviceType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
