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
}
