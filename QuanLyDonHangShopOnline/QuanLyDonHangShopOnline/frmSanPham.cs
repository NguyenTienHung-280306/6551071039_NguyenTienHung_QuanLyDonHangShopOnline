using Microsoft.EntityFrameworkCore;

namespace QuanLyDonHangShopOnline;

// QUẢN LÝ SẢN PHẨM (Thêm / Sửa / Xóa / Tìm kiếm) - dữ liệu lấy từ SQL Server qua EF Core
public partial class frmSanPham : Form
{
    public frmSanPham()
    {
        InitializeComponent();
        Reload();
    }

    // Nạp lại bảng theo từ khóa tìm kiếm
    void Reload()
    {
        var kw = txtTim.Text.Trim().ToLower();
        UI.Run(() =>
        {
            using var db = new AppDbContext();
            dgvSanPham.DataSource = db.SanPhams.AsNoTracking()
                .Where(s => s.TenSP.ToLower().Contains(kw) || s.DanhMuc.ToLower().Contains(kw))
                .OrderBy(s => s.MaSP).ToList();
        });
        UI.Cols(dgvSanPham, ("MaSP", "Mã SP", null), ("TenSP", "Tên sản phẩm", null),
            ("DanhMuc", "Danh mục", null), ("DonGia", "Đơn giá", "N0"), ("TonKho", "Tồn kho", null));
    }

    // Chọn dòng nào thì hiện thông tin lên ô nhập
    private void dgvSanPham_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvSanPham.CurrentRow?.DataBoundItem is not SanPham sp) return;
        txtMaSP.Text = sp.MaSP.ToString();
        txtTenSP.Text = sp.TenSP;
        cboDanhMuc.Text = sp.DanhMuc;
        numDonGia.Value = sp.DonGia;
        numTonKho.Value = sp.TonKho;
    }

    void Clear()
    {
        dgvSanPham.ClearSelection();
        dgvSanPham.CurrentCell = null;
        txtMaSP.Clear(); txtTenSP.Clear(); cboDanhMuc.Text = "";
        numDonGia.Value = 0; numTonKho.Value = 0;
        txtTenSP.Focus();
    }

    bool HopLe()
    {
        if (string.IsNullOrWhiteSpace(txtTenSP.Text)) { MessageBox.Show("Vui lòng nhập tên sản phẩm!"); txtTenSP.Focus(); return false; }
        if (numDonGia.Value <= 0) { MessageBox.Show("Đơn giá phải lớn hơn 0!"); numDonGia.Focus(); return false; }
        return true;
    }

    private void txtTim_TextChanged(object? sender, EventArgs e) => Reload();

    private void btnThem_Click(object? sender, EventArgs e)
    {
        if (!HopLe()) return;
        bool ok = UI.Run(() =>
        {
            using var db = new AppDbContext();
            db.SanPhams.Add(new SanPham
            {
                TenSP = txtTenSP.Text.Trim(),
                DanhMuc = cboDanhMuc.Text.Trim(),
                DonGia = numDonGia.Value,
                TonKho = (int)numTonKho.Value
            });
            db.SaveChanges();
        });
        if (!ok) return;
        Reload(); Clear();
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (dgvSanPham.CurrentRow?.DataBoundItem is not SanPham chon) { MessageBox.Show("Hãy chọn sản phẩm cần sửa!"); return; }
        if (!HopLe()) return;
        bool ok = UI.Run(() =>
        {
            using var db = new AppDbContext();
            var sp = db.SanPhams.Find(chon.MaSP);
            if (sp == null) { MessageBox.Show("Sản phẩm không còn tồn tại!"); return; }
            sp.TenSP = txtTenSP.Text.Trim();
            sp.DanhMuc = cboDanhMuc.Text.Trim();
            sp.DonGia = numDonGia.Value;
            sp.TonKho = (int)numTonKho.Value;
            db.SaveChanges();
        });
        if (ok) Reload();
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (dgvSanPham.CurrentRow?.DataBoundItem is not SanPham chon) { MessageBox.Show("Hãy chọn sản phẩm cần xóa!"); return; }
        if (MessageBox.Show($"Xóa sản phẩm '{chon.TenSP}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        bool ok = UI.Run(() =>
        {
            using var db = new AppDbContext();
            var sp = db.SanPhams.Find(chon.MaSP);
            if (sp == null) return;
            db.SanPhams.Remove(sp);
            db.SaveChanges();
        }, "Không thể xóa: sản phẩm này đã nằm trong đơn hàng.");
        if (!ok) return;
        Reload(); Clear();
    }

    private void btnLamMoi_Click(object? sender, EventArgs e)
    {
        txtTim.Clear();
        Clear();
    }
}
