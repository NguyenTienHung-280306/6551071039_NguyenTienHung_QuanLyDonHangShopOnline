namespace QuanLyDonHangShopOnline
{
    partial class frmTaoDon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.dgvGioHang = new System.Windows.Forms.DataGridView();
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.btnHuy = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.lblTong = new System.Windows.Forms.Label();
            this.grpChon = new System.Windows.Forms.GroupBox();
            this.btnXoaDong = new System.Windows.Forms.Button();
            this.btnThemGio = new System.Windows.Forms.Button();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblSL = new System.Windows.Forms.Label();
            this.cboSanPham = new System.Windows.Forms.ComboBox();
            this.grpKhach = new System.Windows.Forms.GroupBox();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblHoTen = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.pnlDuoi.SuspendLayout();
            this.grpChon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            this.grpKhach.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvGioHang
            // 
            this.dgvGioHang.AllowUserToAddRows = false;
            this.dgvGioHang.AllowUserToDeleteRows = false;
            this.dgvGioHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGioHang.BackgroundColor = System.Drawing.Color.White;
            this.dgvGioHang.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGioHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGioHang.Location = new System.Drawing.Point(0, 195);
            this.dgvGioHang.MultiSelect = false;
            this.dgvGioHang.Name = "dgvGioHang";
            this.dgvGioHang.ReadOnly = true;
            this.dgvGioHang.RowHeadersVisible = false;
            this.dgvGioHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGioHang.Size = new System.Drawing.Size(834, 321);
            this.dgvGioHang.TabIndex = 3;
            // 
            // pnlDuoi
            // 
            this.pnlDuoi.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlDuoi.Controls.Add(this.btnHuy);
            this.pnlDuoi.Controls.Add(this.btnLuu);
            this.pnlDuoi.Controls.Add(this.lblTong);
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Location = new System.Drawing.Point(0, 516);
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Size = new System.Drawing.Size(834, 65);
            this.pnlDuoi.TabIndex = 2;
            // 
            // lblTong
            // 
            this.lblTong.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTong.ForeColor = System.Drawing.Color.Firebrick;
            this.lblTong.Location = new System.Drawing.Point(15, 18);
            this.lblTong.Name = "lblTong";
            this.lblTong.Size = new System.Drawing.Size(400, 30);
            this.lblTong.TabIndex = 0;
            this.lblTong.Text = "Tổng tiền: 0 đ";
            // 
            // btnLuu
            // 
            this.btnLuu.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnLuu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(585, 15);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(140, 36);
            this.btnLuu.TabIndex = 1;
            this.btnLuu.Text = "Lưu đơn hàng";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnHuy.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuy.Location = new System.Drawing.Point(735, 15);
            this.btnHuy.Name = "btnHuy";
            this.btnHuy.Size = new System.Drawing.Size(90, 36);
            this.btnHuy.TabIndex = 2;
            this.btnHuy.Text = "Hủy";
            this.btnHuy.UseVisualStyleBackColor = true;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // grpChon
            // 
            this.grpChon.Controls.Add(this.btnXoaDong);
            this.grpChon.Controls.Add(this.btnThemGio);
            this.grpChon.Controls.Add(this.numSoLuong);
            this.grpChon.Controls.Add(this.lblSL);
            this.grpChon.Controls.Add(this.cboSanPham);
            this.grpChon.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpChon.Location = new System.Drawing.Point(0, 120);
            this.grpChon.Name = "grpChon";
            this.grpChon.Size = new System.Drawing.Size(834, 75);
            this.grpChon.TabIndex = 1;
            this.grpChon.TabStop = false;
            this.grpChon.Text = "Chọn sản phẩm";
            // 
            // cboSanPham
            // 
            this.cboSanPham.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSanPham.Location = new System.Drawing.Point(15, 28);
            this.cboSanPham.Name = "cboSanPham";
            this.cboSanPham.Size = new System.Drawing.Size(340, 25);
            this.cboSanPham.TabIndex = 0;
            // 
            // lblSL
            // 
            this.lblSL.Location = new System.Drawing.Point(370, 30);
            this.lblSL.Name = "lblSL";
            this.lblSL.Size = new System.Drawing.Size(30, 24);
            this.lblSL.TabIndex = 1;
            this.lblSL.Text = "SL:";
            // 
            // numSoLuong
            // 
            this.numSoLuong.Location = new System.Drawing.Point(405, 28);
            this.numSoLuong.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSoLuong.Name = "numSoLuong";
            this.numSoLuong.Size = new System.Drawing.Size(70, 25);
            this.numSoLuong.TabIndex = 2;
            this.numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnThemGio
            // 
            this.btnThemGio.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnThemGio.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThemGio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemGio.ForeColor = System.Drawing.Color.White;
            this.btnThemGio.Location = new System.Drawing.Point(490, 24);
            this.btnThemGio.Name = "btnThemGio";
            this.btnThemGio.Size = new System.Drawing.Size(130, 36);
            this.btnThemGio.TabIndex = 3;
            this.btnThemGio.Text = "Thêm vào giỏ";
            this.btnThemGio.UseVisualStyleBackColor = false;
            this.btnThemGio.Click += new System.EventHandler(this.btnThemGio_Click);
            // 
            // btnXoaDong
            // 
            this.btnXoaDong.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoaDong.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaDong.Location = new System.Drawing.Point(630, 24);
            this.btnXoaDong.Name = "btnXoaDong";
            this.btnXoaDong.Size = new System.Drawing.Size(100, 36);
            this.btnXoaDong.TabIndex = 4;
            this.btnXoaDong.Text = "Xóa dòng";
            this.btnXoaDong.UseVisualStyleBackColor = true;
            this.btnXoaDong.Click += new System.EventHandler(this.btnXoaDong_Click);
            // 
            // grpKhach
            // 
            this.grpKhach.Controls.Add(this.txtDiaChi);
            this.grpKhach.Controls.Add(this.lblDiaChi);
            this.grpKhach.Controls.Add(this.txtSDT);
            this.grpKhach.Controls.Add(this.lblSDT);
            this.grpKhach.Controls.Add(this.txtHoTen);
            this.grpKhach.Controls.Add(this.lblHoTen);
            this.grpKhach.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpKhach.Location = new System.Drawing.Point(0, 0);
            this.grpKhach.Name = "grpKhach";
            this.grpKhach.Size = new System.Drawing.Size(834, 120);
            this.grpKhach.TabIndex = 0;
            this.grpKhach.TabStop = false;
            this.grpKhach.Text = "Thông tin khách hàng";
            // 
            // lblHoTen
            // 
            this.lblHoTen.Location = new System.Drawing.Point(15, 29);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(80, 24);
            this.lblHoTen.TabIndex = 0;
            this.lblHoTen.Text = "Họ tên:";
            // 
            // txtHoTen
            // 
            this.txtHoTen.Location = new System.Drawing.Point(100, 27);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(250, 25);
            this.txtHoTen.TabIndex = 1;
            // 
            // lblSDT
            // 
            this.lblSDT.Location = new System.Drawing.Point(400, 29);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(50, 24);
            this.lblSDT.TabIndex = 2;
            this.lblSDT.Text = "SĐT:";
            // 
            // txtSDT
            // 
            this.txtSDT.Location = new System.Drawing.Point(455, 27);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(200, 25);
            this.txtSDT.TabIndex = 3;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.Location = new System.Drawing.Point(15, 69);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(80, 24);
            this.lblDiaChi.TabIndex = 4;
            this.lblDiaChi.Text = "Địa chỉ:";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(100, 67);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(555, 25);
            this.txtDiaChi.TabIndex = 5;
            // 
            // frmTaoDon
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(834, 581);
            this.Controls.Add(this.dgvGioHang);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.grpChon);
            this.Controls.Add(this.grpKhach);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmTaoDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tạo đơn hàng mới";
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.pnlDuoi.ResumeLayout(false);
            this.grpChon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            this.grpKhach.ResumeLayout(false);
            this.grpKhach.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.GroupBox grpChon;
        private System.Windows.Forms.Button btnXoaDong;
        private System.Windows.Forms.Button btnThemGio;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Label lblSL;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.GroupBox grpKhach;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblHoTen;
    }
}
