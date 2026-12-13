namespace QuanLyDonHangShopOnline;

// QUẢN LÝ ĐƠN HÀNG (tìm kiếm, lọc, xem chi tiết, đổi trạng thái, xóa)
public partial class frmDonHang : Form
{
    public frmDonHang()
    {
        InitializeComponent();
        cboLoc.SelectedIndex = 0;   // "Tất cả"
        Reload();
    }

    void Reload()
    {
        var kw = txtTim.Text.Trim().ToLower();
        var tt = cboLoc.SelectedItem?.ToString() ?? "Tất cả";
        dgvDonHang.DataSource = DataStore.DonHangs
            .Where(d => (tt == "Tất cả" || d.TrangThai == tt) &&
                        (kw == "" || d.MaDon.ToString() == kw || d.TenKhach.ToLower().Contains(kw) || d.SDT.Contains(kw)))
            .OrderByDescending(d => d.NgayDat).ToList();
        UI.Cols(dgvDonHang, ("MaDon", "Mã đơn", null), ("NgayDat", "Ngày đặt", "dd/MM/yyyy HH:mm"),
            ("TenKhach", "Khách hàng", null), ("SDT", "SĐT", null), ("DiaChi", "Địa chỉ", null),
            ("TrangThai", "Trạng thái", null), ("TongTien", "Tổng tiền", "N0"));
        HienChiTiet();
    }

    void HienChiTiet()
    {
        if (dgvDonHang.CurrentRow?.DataBoundItem is not DonHang d) { dgvChiTiet.DataSource = null; return; }
        dgvChiTiet.DataSource = d.ChiTiet.ToList();
        UI.Cols(dgvChiTiet, ("MaSP", "Mã SP", null), ("TenSP", "Sản phẩm", null), ("DonGia", "Đơn giá", "N0"),
            ("SoLuong", "Số lượng", null), ("ThanhTien", "Thành tiền", "N0"));
        cboTrangThai.SelectedItem = d.TrangThai;
    }

    private void txtTim_TextChanged(object? sender, EventArgs e) => Reload();
    private void cboLoc_SelectedIndexChanged(object? sender, EventArgs e) => Reload();
    private void dgvDonHang_SelectionChanged(object? sender, EventArgs e) => HienChiTiet();

    private void btnTaoDon_Click(object? sender, EventArgs e)
    {
        new frmTaoDon().ShowDialog();
        Reload();
    }

    private void btnCapNhat_Click(object? sender, EventArgs e)
    {
        if (dgvDonHang.CurrentRow?.DataBoundItem is not DonHang d) { MessageBox.Show("Hãy chọn một đơn hàng!"); return; }
        var moi = cboTrangThai.SelectedItem?.ToString();
        if (moi == null || moi == d.TrangThai) return;
        if (d.TrangThai == "Đã hủy") { MessageBox.Show("Đơn đã hủy không thể mở lại!"); return; }

        if (moi == "Đã hủy")   // hủy đơn thì hoàn lại tồn kho
            foreach (var ct in d.ChiTiet)
            {
                var sp = DataStore.SanPhams.FirstOrDefault(x => x.MaSP == ct.MaSP);
                if (sp != null) sp.TonKho += ct.SoLuong;
            }
        d.TrangThai = moi;
        Reload();
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (dgvDonHang.CurrentRow?.DataBoundItem is not DonHang d) { MessageBox.Show("Hãy chọn một đơn hàng!"); return; }
        if (d.TrangThai != "Đã hủy") { MessageBox.Show("Chỉ được xóa đơn có trạng thái 'Đã hủy'!"); return; }
        if (MessageBox.Show($"Xóa đơn #{d.MaDon}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        DataStore.DonHangs.Remove(d);
        Reload();
    }
}
