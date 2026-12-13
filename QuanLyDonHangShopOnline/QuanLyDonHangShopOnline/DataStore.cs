using System.ComponentModel;

namespace QuanLyDonHangShopOnline;

// Kho dữ liệu tạm trong bộ nhớ. Buổi sau có thể thay bằng SQL Server / SQLite.
public static class DataStore
{
    public static readonly string[] TrangThai = { "Chờ xác nhận", "Đang giao", "Hoàn thành", "Đã hủy" };

    public static BindingList<SanPham> SanPhams { get; } = new();
    public static BindingList<DonHang> DonHangs { get; } = new();
    public static int NextSP = 1;
    public static int NextDon = 1;

    static DataStore()
    {
        void Them(string ten, string dm, decimal gia, int ton) =>
            SanPhams.Add(new SanPham { MaSP = NextSP++, TenSP = ten, DanhMuc = dm, DonGia = gia, TonKho = ton });

        Them("Áo thun basic", "Thời trang", 150000, 50);
        Them("Quần jean nam", "Thời trang", 320000, 30);
        Them("Tai nghe Bluetooth", "Phụ kiện", 450000, 20);
        Them("Ốp lưng iPhone", "Phụ kiện", 90000, 100);
        Them("Balo laptop", "Túi xách", 380000, 15);

        var sp = SanPhams;
        DonHangs.Add(new DonHang
        {
            MaDon = NextDon++, NgayDat = DateTime.Now.AddDays(-2), TenKhach = "Nguyễn Văn An",
            SDT = "0901234567", DiaChi = "Quận 1, TP.HCM", TrangThai = "Hoàn thành",
            ChiTiet = { new ChiTietDon { MaSP = 1, TenSP = sp[0].TenSP, DonGia = sp[0].DonGia, SoLuong = 2 } }
        });
        DonHangs.Add(new DonHang
        {
            MaDon = NextDon++, NgayDat = DateTime.Now.AddDays(-1), TenKhach = "Trần Thị Bình",
            SDT = "0912345678", DiaChi = "Thủ Đức, TP.HCM", TrangThai = "Đang giao",
            ChiTiet = {
                new ChiTietDon { MaSP = 3, TenSP = sp[2].TenSP, DonGia = sp[2].DonGia, SoLuong = 1 },
                new ChiTietDon { MaSP = 4, TenSP = sp[3].TenSP, DonGia = sp[3].DonGia, SoLuong = 2 } }
        });
    }
}
