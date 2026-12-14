using System.ComponentModel;

namespace QuanLyDonHangShopOnline;

// Bảng ChiTietDon
public class ChiTietDon
{
    public int MaDon { get; set; }
    public int MaSP { get; set; }
    public string TenSP { get; set; } = "";
    public decimal DonGia { get; set; }
    public int SoLuong { get; set; }

    public decimal ThanhTien => DonGia * SoLuong;

    [Browsable(false)] public DonHang? DonHang { get; set; }
    [Browsable(false)] public SanPham? SanPham { get; set; }
}
