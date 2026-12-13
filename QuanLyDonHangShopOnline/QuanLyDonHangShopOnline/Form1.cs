namespace QuanLyDonHangShopOnline;

// MÀN HÌNH CHÍNH: menu + thống kê nhanh + đơn hàng gần đây
public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        Activated += (s, e) => RefreshStats();   // quay lại form chính thì cập nhật số liệu
        RefreshStats();
    }

    private void btnSanPham_Click(object? sender, EventArgs e) => new frmSanPham().ShowDialog();
    private void btnDonHang_Click(object? sender, EventArgs e) => new frmDonHang().ShowDialog();
    private void btnTaoDon_Click(object? sender, EventArgs e) => new frmTaoDon().ShowDialog();
    private void btnThoat_Click(object? sender, EventArgs e) => Close();

    void RefreshStats()
    {
        lblSP.Text = DataStore.SanPhams.Count.ToString();
        lblDon.Text = DataStore.DonHangs.Count.ToString();
        lblCho.Text = DataStore.DonHangs.Count(d => d.TrangThai == "Chờ xác nhận").ToString();
        lblDT.Text = DataStore.DonHangs.Where(d => d.TrangThai == "Hoàn thành").Sum(d => d.TongTien).ToString("N0") + " đ";

        dgvGanDay.DataSource = DataStore.DonHangs.OrderByDescending(d => d.NgayDat).Take(5).ToList();
        UI.Cols(dgvGanDay, ("MaDon", "Mã đơn", null), ("NgayDat", "Ngày đặt", "dd/MM/yyyy HH:mm"),
            ("TenKhach", "Khách hàng", null), ("SDT", "SĐT", null), ("DiaChi", "Địa chỉ", null),
            ("TrangThai", "Trạng thái", null), ("TongTien", "Tổng tiền", "N0"));
    }
}
