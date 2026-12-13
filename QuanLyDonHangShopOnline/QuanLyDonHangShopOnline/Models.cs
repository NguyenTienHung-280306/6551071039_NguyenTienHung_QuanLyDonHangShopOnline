using System.ComponentModel;

namespace QuanLyDonHangShopOnline;

public class SanPham
{
    public int MaSP { get; set; }
    public string TenSP { get; set; } = "";
    public string DanhMuc { get; set; } = "";
    public decimal DonGia { get; set; }
    public int TonKho { get; set; }

    // Hiển thị trong ComboBox khi tạo đơn
    public override string ToString() => $"{TenSP} - {DonGia:N0}đ (còn {TonKho})";
}

public class ChiTietDon
{
    public int MaSP { get; set; }
    public string TenSP { get; set; } = "";
    public decimal DonGia { get; set; }
    public int SoLuong { get; set; }
    public decimal ThanhTien => DonGia * SoLuong;
}

public class DonHang
{
    public int MaDon { get; set; }
    public DateTime NgayDat { get; set; } = DateTime.Now;
    public string TenKhach { get; set; } = "";
    public string SDT { get; set; } = "";
    public string DiaChi { get; set; } = "";
    public string TrangThai { get; set; } = "Chờ xác nhận";
    public decimal TongTien => ChiTiet.Sum(c => c.ThanhTien);

    [Browsable(false)]
    public List<ChiTietDon> ChiTiet { get; set; } = new();
}
