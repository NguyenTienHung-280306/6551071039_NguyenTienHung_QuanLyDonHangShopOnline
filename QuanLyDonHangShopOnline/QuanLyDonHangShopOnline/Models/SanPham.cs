namespace QuanLyDonHangShopOnline;

// Bảng SanPham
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
