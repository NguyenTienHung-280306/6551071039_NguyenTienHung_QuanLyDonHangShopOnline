using Microsoft.EntityFrameworkCore;

namespace QuanLyDonHangShopOnline;

// QUẢN LÝ ĐƠN HÀNG (tìm kiếm, lọc, xem chi tiết, đổi trạng thái, xóa) - dữ liệu từ SQL Server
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
        var kw = txtTim.Text.Trim();
        var tt = cboLoc.SelectedItem?.ToString() ?? "Tất cả";

        UI.Run(() =>
        {
            using var db = new AppDbContext();
            var q = db.DonHangs.Include(d => d.ChiTiet).AsNoTracking().AsQueryable();
            if (tt != "Tất cả") q = q.Where(d => d.TrangThai == tt);
            if (kw != "")
            {
                bool laSo = int.TryParse(kw, out int ma);
                q = q.Where(d => (laSo && d.MaDon == ma) || d.TenKhach.Contains(kw) || d.SDT.Contains(kw));
            }
            dgvDonHang.DataSource = q.OrderByDescending(d => d.NgayDat).ToList();
        });

        UI.Cols(dgvDonHang, ("MaDon", "Mã đơn", null), ("NgayDat", "Ngày đặt", "dd/MM/yyyy HH:mm"),
            ("TenKhach", "Khách hàng", null), ("SDT", "SĐT", null), ("DiaChi", "Địa chỉ", null),
            ("TrangThai", "Trạng thái", null), ("TongTien", "Tổng tiền", "N0"));
        HienChiTiet();
    }

    void HienChiTiet()
    {
        if (dgvDonHang.CurrentRow?.DataBoundItem is not DonHang d) { dgvChiTiet.DataSource = null; return; }
        dgvChiTiet.DataSource = d.ChiTiet.ToList();
        UI.Hide(dgvChiTiet, "MaDon");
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
        if (dgvDonHang.CurrentRow?.DataBoundItem is not DonHang chon) { MessageBox.Show("Hãy chọn một đơn hàng!"); return; }
        var moi = cboTrangThai.SelectedItem?.ToString();
        if (moi == null || moi == chon.TrangThai) return;

        string? loi = null;
        bool ok = UI.Run(() =>
        {
            using var db = new AppDbContext();
            var don = db.DonHangs.Include(d => d.ChiTiet).FirstOrDefault(d => d.MaDon == chon.MaDon);
            if (don == null) { loi = "Đơn hàng không còn tồn tại!"; return; }
            if (don.TrangThai == "Đã hủy") { loi = "Đơn đã hủy không thể mở lại!"; return; }

            if (moi == "Đã hủy")   // hủy đơn thì hoàn lại tồn kho
                foreach (var ct in don.ChiTiet)
                {
                    var sp = db.SanPhams.Find(ct.MaSP);
                    if (sp != null) sp.TonKho += ct.SoLuong;
                }
            don.TrangThai = moi;
            db.SaveChanges();
        });

        if (loi != null) MessageBox.Show(loi);
        if (ok) Reload();
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (dgvDonHang.CurrentRow?.DataBoundItem is not DonHang chon) { MessageBox.Show("Hãy chọn một đơn hàng!"); return; }
        if (chon.TrangThai != "Đã hủy") { MessageBox.Show("Chỉ được xóa đơn có trạng thái 'Đã hủy'!"); return; }
        if (MessageBox.Show($"Xóa đơn #{chon.MaDon}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        bool ok = UI.Run(() =>
        {
            using var db = new AppDbContext();
            var don = db.DonHangs.Find(chon.MaDon);
            if (don == null) return;
            db.DonHangs.Remove(don);   // chi tiết đơn tự xóa theo (ON DELETE CASCADE)
            db.SaveChanges();
        });
        if (ok) Reload();
    }
}
