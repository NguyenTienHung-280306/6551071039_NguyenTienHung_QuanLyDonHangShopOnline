using Microsoft.EntityFrameworkCore;

namespace QuanLyDonHangShopOnline;

public static class UI
{
    // Đặt tiêu đề cột cho DataGridView: (tên thuộc tính, tiêu đề, định dạng)
    public static void Cols(DataGridView g, params (string name, string text, string? fmt)[] cols)
    {
        foreach (var c in cols)
        {
            var col = g.Columns[c.name];
            if (col == null) continue;
            col.HeaderText = c.text;
            if (c.fmt != null) col.DefaultCellStyle.Format = c.fmt;
        }
    }

    // Ẩn các cột không cần hiển thị
    public static void Hide(DataGridView g, params string[] names)
    {
        foreach (var n in names)
            if (g.Columns[n] != null) g.Columns[n]!.Visible = false;
    }

    // Chạy thao tác với CSDL, bắt lỗi và báo cho người dùng. Trả về true nếu thành công.
    public static bool Run(Action action, string? loiRangBuoc = null)
    {
        try { action(); return true; }
        catch (DbUpdateException ex)
        {
            MessageBox.Show(loiRangBuoc ?? ("Lỗi lưu dữ liệu:\n" + (ex.InnerException?.Message ?? ex.Message)),
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi cơ sở dữ liệu:\n" + (ex.InnerException?.Message ?? ex.Message) +
                "\n\nKiểm tra lại chuỗi kết nối trong AppDbContext.cs",
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }
}
