using IPS.DomainEntities.SHTT;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IPS.DomainEntities.Configurations;

public partial class NhanHieuConfiguration : IEntityTypeConfiguration<NhanHieu>
{
    public void Configure(EntityTypeBuilder<NhanHieu> entity)
    {
        entity.HasKey(e => e.AutoNumber);

        entity.ToTable("NhanHieu");

        entity.Property(e => e.AutoNumber).ValueGeneratedOnAdd();
        entity.Property(e => e.SoDon).HasMaxLength(20);
        entity.Property(e => e.MauNhanUrl).HasMaxLength(500).IsUnicode(false);
        entity.Property(e => e.NgayNopDon).HasColumnType("datetime");
        entity.Property(e => e.LoaiDon1).HasMaxLength(50);
        entity.Property(e => e.LoaiDon2).HasMaxLength(50);
        entity.Property(e => e.SoBang).HasMaxLength(20);
        entity.Property(e => e.NgayCapBang).HasColumnType("datetime");
        entity.Property(e => e.NgayHetHan).HasColumnType("datetime");
        entity.Property(e => e.TrangThai).HasMaxLength(1000);
        entity.Property(e => e.CongBo).HasMaxLength(1000);
        entity.Property(e => e.NhanHieuVi).HasMaxLength(1000).HasColumnName("NhanHieuVI");
        entity.Property(e => e.NhanHieuEn).HasMaxLength(1000).HasColumnName("NhanHieuEN");
        entity.Property(e => e.MauSacNhanHieu).HasMaxLength(4000);
        entity.Property(e => e.ChiTietVeDuLieuUuTien).HasMaxLength(1000);
        entity.Property(e => e.NhomSanPhamDichVu).HasColumnType("nvarchar(max)");
        entity.Property(e => e.PhanLoaiHinh).HasMaxLength(1000);
        entity.Property(e => e.DaiDienShcnTen).HasMaxLength(1000).HasColumnName("DaiDienSHCN_Ten");
        entity.Property(e => e.DaiDienShcnDiaChi).HasMaxLength(1000).HasColumnName("DaiDienSHCN_DiaChi");
        entity.Property(e => e.DaiDienShcnFull).HasMaxLength(1000).HasColumnName("DaiDienSHCN_Full");
        entity.Property(e => e.NhanHieu571).HasMaxLength(4000);
        entity.Property(e => e.NhanHieuDichThuat).HasMaxLength(4000);
        entity.Property(e => e.KieuCuaMauNhan).HasMaxLength(1000);
        entity.Property(e => e.YeuToLoaiTru).HasMaxLength(1000);
        entity.Property(e => e.ChuDonTen).HasMaxLength(1000).HasColumnName("ChuDon_Ten");
        entity.Property(e => e.ChuDonDiaChi).HasMaxLength(1000).HasColumnName("ChuDon_DiaChi");
        entity.Property(e => e.ChuDonFull).HasMaxLength(1000).HasColumnName("ChuDon_Full");
        entity.Property(e => e.ChuDonNgayCapNhat).HasColumnType("datetime").HasColumnName("ChuDon_NgayCapNhat");
        entity.Property(e => e.ChuDonAll).HasMaxLength(4000).HasColumnName("ChuDon_All");
        entity.Property(e => e.TienTrinhXuLy).HasMaxLength(4000);
        entity.Property(e => e.LastUpdated).HasColumnType("datetime");
        entity.Property(e => e.LastLuceneIndex).HasColumnType("datetime");
        entity.Property(e => e.ChuDonSearchKey).HasMaxLength(1000).HasColumnName("ChuDon_SearchKey");
        entity.Property(e => e.IsHiddenOnWipoPublish);
        entity.Property(e => e.CongBoATime).HasColumnType("datetime").HasColumnName("CongBoA_Time");
        entity.Property(e => e.CongBoASo).HasMaxLength(20).HasColumnName("CongBoA_So");
        entity.Property(e => e.CongBoBTime).HasColumnType("datetime").HasColumnName("CongBoB_Time");
        entity.Property(e => e.CongBoBSo).HasMaxLength(20).HasColumnName("CongBoB_So");
        entity.Property(e => e.TimeCreated).HasColumnType("datetime");
        entity.Property(e => e.Sign).HasMaxLength(100).IsUnicode(false);
        entity.Property(e => e.LastCheckButUnchanged).HasColumnType("datetime");
        entity.Property(e => e.LastUpdateOrCheck).HasColumnType("datetime");
        entity.Property(e => e.NhanHieuAmThanh).HasMaxLength(1000);
        entity.Property(e => e.PhienAm561).HasMaxLength(4000);
        entity.Property(e => e.NhomSanPhamDichVuCanNotCalculate).HasColumnName("NhomSanPhamDichVu_CanNotCalculate");
        entity.Property(e => e.NgayHetHanCanNotCalculate).HasColumnName("NgayHetHan_CanNotCalculate");
        entity.Property(e => e.IsMadrid);
        entity.Property(e => e.ChecksumSpdv).HasColumnName("ChecksumSPDV");
        entity.Property(e => e.ChecksumYtlt).HasColumnName("ChecksumYTLT");
        entity.Property(e => e.NhomSanPhamDichVuLang).HasMaxLength(10).IsUnicode(false).HasColumnName("NhomSanPhamDichVu_Lang");
        entity.Property(e => e.TrangThaiSub).HasMaxLength(1000);
        entity.Property(e => e.IsDownloadLogo);
        entity.Property(e => e.HasFlagNeedToBuildIndex);
        entity.Property(e => e.IsNeedBuildIndex);
        entity.Property(e => e.ChuDonThanhPho).HasMaxLength(100).HasColumnName("ChuDon_ThanhPho");
        entity.Property(e => e.LastFetchError).HasColumnType("datetime");
        entity.Property(e => e.DaiDienShcnTenChuanHoa).HasMaxLength(1000).HasColumnName("DaiDienSHCN_Ten_ChuanHoa");
        entity.Property(e => e.SoDonNam).HasColumnName("SoDon_Nam");
        entity.Property(e => e.TrangThaiNumber).HasColumnName("TrangThai_Number");
        entity.Property(e => e.IsSoDon4);

        OnConfigurePartial(entity);
    }

    partial void OnConfigurePartial(EntityTypeBuilder<NhanHieu> modelBuilder);
}
