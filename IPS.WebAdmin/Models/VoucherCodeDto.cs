using System;

namespace IPS.WebAdmin.Models
{
    /// <summary>
    /// [windsurf]: DTO chứa thông tin chi tiết của mã voucher để trả về cho client
    /// </summary>
    public class VoucherCodeDto
    {
        public int Id { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Mã voucher là bắt buộc")]
    public string? Code { get; set; }

        public byte? DiscountType { get; set; }

    public string? DiscountTypeName { get; set; }

        [System.ComponentModel.DataAnnotations.Range(0, double.MaxValue, ErrorMessage = "Giá trị giảm phải lớn hơn hoặc bằng 0")]
        public decimal DiscountValue { get; set; }

    public string? DiscountValueFormatted { get; set; }

        [System.ComponentModel.DataAnnotations.DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Ngày bắt đầu là bắt buộc")]
        public DateTime StartDate { get; set; }

        [System.ComponentModel.DataAnnotations.DataType(System.ComponentModel.DataAnnotations.DataType.Date)]
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Ngày kết thúc là bắt buộc")]
        public DateTime EndDate { get; set; }

        public byte? Status { get; set; }

    public string? StatusName { get; set; }

    public string? StatusBadgeClass { get; set; }

        public int? TotalQuantity { get; set; }

        public int? UsedQuantity { get; set; }

        public DateTime? TimeCreated { get; set; }

        public string? PackageTypeJsonArray { get; set; }
    }
}
