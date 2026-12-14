using Microsoft.EntityFrameworkCore;

namespace QuanLyDonHangShopOnline;

// MÀN HÌNH CHÍNH: menu + thống kê nhanh + đơn hàng gần đây
public partial class Form1 : Form
{
    bool daBaoLoi = false;   // tránh hiện thông báo lỗi lặp lại mỗi lần form được kích hoạt

    public Form1()
    {
        InitializeComponent();
        Activated += (s, e) => RefreshStats();   // mở form lần đầu hoặc quay lại từ form con đều cập nhật
    }

    private void btnSanPham_Click(object? sender, EventArgs e) => new frmSanPham().ShowDialog();
    private void btnDonHang_Click(object? sender, EventArgs e) => new frmDonHang().ShowDialog();
    private void btnTaoDon_Click(object? sender, EventArgs e) => new frmTaoDon().ShowDialog();
    private void btnThoat_Click(object? sender, EventArgs e) => Close();

    void RefreshStats()
    {
        try
        {
            using var db = new AppDbContext();
            lblSP.Text = db.SanPhams.Count().ToString();
            lblDon.Text = db.DonHangs.Count().ToString();
            lblCho.Text = db.DonHangs.Count(d => d.TrangThai == "Chờ xác nhận").ToString();

            decimal doanhThu = db.ChiTietDons
                .Where(c => c.DonHang!.TrangThai == "Hoàn thành")
                .Sum(c => (decimal?)(c.DonGia * c.SoLuong)) ?? 0;
            lblDT.Text = doanhThu.ToString("N0") + " đ";

            dgvGanDay.DataSource = db.DonHangs.Include(d => d.ChiTiet).AsNoTracking()
                .OrderByDescending(d => d.NgayDat).Take(5).ToList();
            UI.Cols(dgvGanDay, ("MaDon", "Mã đơn", null), ("NgayDat", "Ngày đặt", "dd/MM/yyyy HH:mm"),
                ("TenKhach", "Khách hàng", null), ("SDT", "SĐT", null), ("DiaChi", "Địa chỉ", null),
                ("TrangThai", "Trạng thái", null), ("TongTien", "Tổng tiền", "N0"));
            daBaoLoi = false;
        }
        catch (Exception ex)
        {
            if (daBaoLoi) return;
            daBaoLoi = true;
            MessageBox.Show("Không kết nối được cơ sở dữ liệu:\n" + (ex.InnerException?.Message ?? ex.Message) +
                "\n\nKiểm tra lại chuỗi kết nối trong AppDbContext.cs và đảm bảo đã chạy script SQL.",
                "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
