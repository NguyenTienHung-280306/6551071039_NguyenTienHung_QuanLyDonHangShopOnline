using Microsoft.EntityFrameworkCore;
using System.ComponentModel;

namespace QuanLyDonHangShopOnline;

// TẠO ĐƠN HÀNG MỚI (thông tin khách + giỏ hàng) - lưu vào SQL Server qua EF Core
public partial class frmTaoDon : Form
{
    readonly BindingList<ChiTietDon> gio = new();   // giỏ hàng tạm

    public frmTaoDon()
    {
        InitializeComponent();

        UI.Run(() =>
        {
            using var db = new AppDbContext();
            cboSanPham.DataSource = db.SanPhams.AsNoTracking()
                .Where(s => s.TonKho > 0).OrderBy(s => s.TenSP).ToList();
        });

        dgvGioHang.DataSource = gio;
        UI.Hide(dgvGioHang, "MaDon");
        UI.Cols(dgvGioHang, ("MaSP", "Mã SP", null), ("TenSP", "Sản phẩm", null), ("DonGia", "Đơn giá", "N0"),
            ("SoLuong", "Số lượng", null), ("ThanhTien", "Thành tiền", "N0"));
        CapNhatTong();
    }

    void CapNhatTong() => lblTong.Text = "Tổng tiền: " + gio.Sum(c => c.ThanhTien).ToString("N0") + " đ";

    private void btnThemGio_Click(object? sender, EventArgs e)
    {
        if (cboSanPham.SelectedItem is not SanPham sp) { MessageBox.Show("Chưa có sản phẩm để chọn!"); return; }
        int sl = (int)numSoLuong.Value;
        var dong = gio.FirstOrDefault(c => c.MaSP == sp.MaSP);
        int daCo = dong?.SoLuong ?? 0;
        if (daCo + sl > sp.TonKho) { MessageBox.Show($"Không đủ hàng! Tồn kho chỉ còn {sp.TonKho}."); return; }

        if (dong == null)
            gio.Add(new ChiTietDon { MaSP = sp.MaSP, TenSP = sp.TenSP, DonGia = sp.DonGia, SoLuong = sl });
        else
        {
            dong.SoLuong += sl;
            gio.ResetBindings();
        }
        numSoLuong.Value = 1;
        CapNhatTong();
    }

    private void btnXoaDong_Click(object? sender, EventArgs e)
    {
        if (dgvGioHang.CurrentRow?.DataBoundItem is ChiTietDon ct)
        {
            gio.Remove(ct);
            CapNhatTong();
        }
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtHoTen.Text)) { MessageBox.Show("Vui lòng nhập họ tên khách hàng!"); txtHoTen.Focus(); return; }
        if (string.IsNullOrWhiteSpace(txtSDT.Text) || !txtSDT.Text.Trim().All(char.IsDigit))
        { MessageBox.Show("Số điện thoại không hợp lệ!"); txtSDT.Focus(); return; }
        if (gio.Count == 0) { MessageBox.Show("Giỏ hàng đang trống!"); return; }

        string? loi = null;
        int maDon = 0;
        bool ok = UI.Run(() =>
        {
            using var db = new AppDbContext();

            // Kiểm tra lại tồn kho thực tế trong CSDL rồi trừ kho
            foreach (var ct in gio)
            {
                var sp = db.SanPhams.Find(ct.MaSP);
                if (sp == null) { loi = $"Sản phẩm '{ct.TenSP}' không còn tồn tại!"; return; }
                if (sp.TonKho < ct.SoLuong) { loi = $"Sản phẩm '{sp.TenSP}' chỉ còn {sp.TonKho} trong kho!"; return; }
                sp.TonKho -= ct.SoLuong;
            }

            var don = new DonHang
            {
                NgayDat = DateTime.Now,
                TenKhach = txtHoTen.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                TrangThai = "Chờ xác nhận",
                ChiTiet = gio.Select(c => new ChiTietDon
                {
                    MaSP = c.MaSP, TenSP = c.TenSP, DonGia = c.DonGia, SoLuong = c.SoLuong
                }).ToList()
            };
            db.DonHangs.Add(don);
            db.SaveChanges();   // lưu đơn + chi tiết + trừ kho trong cùng một giao dịch
            maDon = don.MaDon;
        });

        if (!ok) return;
        if (loi != null) { MessageBox.Show(loi); return; }

        MessageBox.Show($"Đã tạo đơn hàng #{maDon} thành công!", "Thông báo");
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnHuy_Click(object? sender, EventArgs e) => Close();
}
