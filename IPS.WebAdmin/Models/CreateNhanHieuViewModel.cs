using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace IPS.WebAdmin.Models;

public class CreateNhanHieuViewModel
{
    // Thông tin đơn cơ bản
    [Required(ErrorMessage = "Số đơn là bắt buộc")]
    [Display(Name = "Số đơn")]
    public string SoDon { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ngày nộp đơn là bắt buộc")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày nộp đơn")]
    public DateTime NgayNopDon { get; set; } = DateTime.Today;

    // Thông tin nhãn hiệu
    [Display(Name = "Nhãn hiệu (VI)")]
    public string? NhanHieuVi { get; set; }

    [Display(Name = "Nhãn hiệu (EN)")]
    public string? NhanHieuEn { get; set; }

    [Display(Name = "Màu sắc nhãn hiệu")]
    public string? MauSacNhanHieu { get; set; }

    [Display(Name = "Kiểu của mẫu nhãn")]
    public string? KieuCuaMauNhan { get; set; }

    [Display(Name = "Yếu tố loại trừ")]
    public string? YeuToLoaiTru { get; set; }

    [Display(Name = "Nhãn hiệu 571")]
    public string? NhanHieu571 { get; set; }

    [Display(Name = "Bản dịch thuật")]
    public string? NhanHieuDichThuat { get; set; }

    [Display(Name = "Nhóm sản phẩm/dịch vụ")]
    public string? NhomSanPhamDichVu { get; set; }

    [Display(Name = "Phân loại hình")]
    public string? PhanLoaiHinh { get; set; }

    [Display(Name = "Trạng thái")]
    public string? TrangThai { get; set; } = "Hoạt động";

    [Display(Name = "Trạng thái phụ")]
    public string? TrangThaiSub { get; set; }

    // Thông tin đơn chi tiết
    [Display(Name = "Loại đơn 1")]
    public string? LoaiDon1 { get; set; }

    [Display(Name = "Loại đơn 2")]
    public string? LoaiDon2 { get; set; }

    [Display(Name = "Số bằng")]
    public string? SoBang { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Ngày cấp bằng")]
    public DateTime? NgayCapBang { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Ngày hết hạn")]
    public DateTime? NgayHetHan { get; set; }

    [Display(Name = "Công bố")]
    public string? CongBo { get; set; }

    [Display(Name = "Chi tiết về dữ liệu ưu tiên")]
    public string? ChiTietVeDuLieuUuTien { get; set; }

    // Thông tin chủ đơn
    [Display(Name = "Tên chủ đơn")]
    public string? ChuDonTen { get; set; }

    [Display(Name = "Địa chỉ chủ đơn")]
    public string? ChuDonDiaChi { get; set; }

    [Display(Name = "Thành phố chủ đơn")]
    public string? ChuDonThanhPho { get; set; }

    [Display(Name = "Thông tin đầy đủ chủ đơn")]
    public string? ChuDonFull { get; set; }

    // Thông tin đại diện SHCN
    [Display(Name = "Tên đại diện SHCN")]
    public string? DaiDienShcnTen { get; set; }

    [Display(Name = "Địa chỉ đại diện SHCN")]
    public string? DaiDienShcnDiaChi { get; set; }

    [Display(Name = "Thông tin đầy đủ đại diện SHCN")]
    public string? DaiDienShcnFull { get; set; }

    // Tiến trình xử lý
    [Display(Name = "Tiến trình xử lý")]
    public string? TienTrinhXuLy { get; set; }

    // Logo
    [Display(Name = "Logo nhãn hiệu")]
    public IFormFile? LogoFile { get; set; }
}
