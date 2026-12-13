using System.ComponentModel;

namespace QuanLyDonHangShopOnline;

// TẠO ĐƠN HÀNG MỚI (thông tin khách + giỏ hàng)
public partial class frmTaoDon : Form
{
    readonly BindingList<ChiTietDon> gio = new();   // giỏ hàng tạm

    public frmTaoDon()
    {
        InitializeComponent();
        cboSanPham.DataSource = DataStore.SanPhams.Where(s => s.TonKho > 0).ToList();
        dgvGioHang.DataSource = gio;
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

        var don = new DonHang
        {
            MaDon = DataStore.NextDon++,
            NgayDat = DateTime.Now,
            TenKhach = txtHoTen.Text.Trim(),
            SDT = txtSDT.Text.Trim(),
            DiaChi = txtDiaChi.Text.Trim(),
            TrangThai = "Chờ xác nhận",
            ChiTiet = gio.ToList()
        };
        // Trừ tồn kho
        foreach (var ct in don.ChiTiet)
        {
            var sp = DataStore.SanPhams.FirstOrDefault(x => x.MaSP == ct.MaSP);
            if (sp != null) sp.TonKho -= ct.SoLuong;
        }
        DataStore.DonHangs.Insert(0, don);
        MessageBox.Show($"Đã tạo đơn hàng #{don.MaDon} thành công!", "Thông báo");
        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnHuy_Click(object? sender, EventArgs e) => Close();
}
