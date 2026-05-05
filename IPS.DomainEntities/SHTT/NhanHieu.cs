using System;

namespace IPS.DomainEntities.SHTT;

public partial class NhanHieu
{
    public string? Phash { get; set; }
    public string SoDon { get; set; } = null!;

    public long AutoNumber { get; set; }

    public string? MauNhanUrl { get; set; }

    public DateTime NgayNopDon { get; set; }

    public string? LoaiDon1 { get; set; }

    public string? LoaiDon2 { get; set; }

    public string? SoBang { get; set; }

    public DateTime? NgayCapBang { get; set; }

    public DateTime? NgayHetHan { get; set; }

    public string? TrangThai { get; set; }

    public string? CongBo { get; set; }

    public string? NhanHieuVi { get; set; }

    public string? NhanHieuEn { get; set; }

    public string? MauSacNhanHieu { get; set; }

    public string? ChiTietVeDuLieuUuTien { get; set; }

    public string? NhomSanPhamDichVu { get; set; }

    public string? PhanLoaiHinh { get; set; }

    public string? DaiDienShcnTen { get; set; }

    public string? DaiDienShcnDiaChi { get; set; }

    public string? DaiDienShcnFull { get; set; }

    public string? NhanHieu571 { get; set; }

    public string? NhanHieuDichThuat { get; set; }

    public string? KieuCuaMauNhan { get; set; }

    public string? YeuToLoaiTru { get; set; }

    public string? ChuDonTen { get; set; }

    public string? ChuDonDiaChi { get; set; }

    public string? ChuDonFull { get; set; }

    public DateTime? ChuDonNgayCapNhat { get; set; }

    public string? ChuDonAll { get; set; }

    public string? TienTrinhXuLy { get; set; }

    public DateTime? LastUpdated { get; set; }

    public DateTime? LastLuceneIndex { get; set; }

    public string? ChuDonSearchKey { get; set; }

    public bool? IsHiddenOnWipoPublish { get; set; }

    public DateTime? CongBoATime { get; set; }

    public string? CongBoASo { get; set; }

    public DateTime? CongBoBTime { get; set; }

    public string? CongBoBSo { get; set; }

    public DateTime? TimeCreated { get; set; }

    public string? Sign { get; set; }

    public DateTime? LastCheckButUnchanged { get; set; }

    public DateTime? LastUpdateOrCheck { get; set; }

    public string? NhanHieuAmThanh { get; set; }

    public string? PhienAm561 { get; set; }

    public bool? NhomSanPhamDichVuCanNotCalculate { get; set; }

    public bool? NgayHetHanCanNotCalculate { get; set; }

    public bool? IsMadrid { get; set; }

    public int? ChecksumSpdv { get; set; }

    public int? ChecksumYtlt { get; set; }

    public string? NhomSanPhamDichVuLang { get; set; }

    public string? TrangThaiSub { get; set; }

    public bool? IsDownloadLogo { get; set; }

    public bool? HasFlagNeedToBuildIndex { get; set; }

    public int IsNeedBuildIndex { get; set; }

    public string? ChuDonThanhPho { get; set; }

    public DateTime? LastFetchError { get; set; }

    public string? DaiDienShcnTenChuanHoa { get; set; }

    public short? SoDonNam { get; set; }

    public short? TrangThaiNumber { get; set; }

    public int IsSoDon4 { get; set; }
}
