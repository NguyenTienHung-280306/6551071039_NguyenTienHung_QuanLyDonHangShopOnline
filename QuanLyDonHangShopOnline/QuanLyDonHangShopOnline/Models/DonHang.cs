using System.ComponentModel;

namespace QuanLyDonHangShopOnline;

// Bảng DonHang
public class DonHang
{
    public int MaDon { get; set; }
    public DateTime NgayDat { get; set; } = DateTime.Now;
    public string TenKhach { get; set; } = "";
    public string SDT { get; set; } = "";
    public string DiaChi { get; set; } = "";
    public string TrangThai { get; set; } = "Chờ xác nhận";

    // Không lưu trong DB, tính từ chi tiết đơn (cần Include(d => d.ChiTiet) khi truy vấn)
    public decimal TongTien => ChiTiet.Sum(c => c.ThanhTien);

    [Browsable(false)]
    public List<ChiTietDon> ChiTiet { get; set; } = new();
}
