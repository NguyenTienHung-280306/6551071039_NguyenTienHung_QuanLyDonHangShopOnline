namespace QuanLyDonHangShopOnline
{
    partial class frmSanPham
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
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.pnlNhap = new System.Windows.Forms.Panel();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.numTonKho = new System.Windows.Forms.NumericUpDown();
            this.lblTon = new System.Windows.Forms.Label();
            this.numDonGia = new System.Windows.Forms.NumericUpDown();
            this.lblGia = new System.Windows.Forms.Label();
            this.cboDanhMuc = new System.Windows.Forms.ComboBox();
            this.lblDanhMuc = new System.Windows.Forms.Label();
            this.txtTenSP = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtMaSP = new System.Windows.Forms.TextBox();
            this.lblMa = new System.Windows.Forms.Label();
            this.pnlTim = new System.Windows.Forms.Panel();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.lblTim = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.pnlNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTonKho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).BeginInit();
            this.pnlTim.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvSanPham
            // 
            this.dgvSanPham.AllowUserToAddRows = false;
            this.dgvSanPham.AllowUserToDeleteRows = false;
            this.dgvSanPham.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSanPham.BackgroundColor = System.Drawing.Color.White;
            this.dgvSanPham.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSanPham.Location = new System.Drawing.Point(0, 50);
            this.dgvSanPham.MultiSelect = false;
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.ReadOnly = true;
            this.dgvSanPham.RowHeadersVisible = false;
            this.dgvSanPham.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSanPham.Size = new System.Drawing.Size(614, 471);
            this.dgvSanPham.TabIndex = 0;
            this.dgvSanPham.SelectionChanged += new System.EventHandler(this.dgvSanPham_SelectionChanged);
            // 
            // pnlNhap
            // 
            this.pnlNhap.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlNhap.Controls.Add(this.btnLamMoi);
            this.pnlNhap.Controls.Add(this.btnXoa);
            this.pnlNhap.Controls.Add(this.btnSua);
            this.pnlNhap.Controls.Add(this.btnThem);
            this.pnlNhap.Controls.Add(this.numTonKho);
            this.pnlNhap.Controls.Add(this.lblTon);
            this.pnlNhap.Controls.Add(this.numDonGia);
            this.pnlNhap.Controls.Add(this.lblGia);
            this.pnlNhap.Controls.Add(this.cboDanhMuc);
            this.pnlNhap.Controls.Add(this.lblDanhMuc);
            this.pnlNhap.Controls.Add(this.txtTenSP);
            this.pnlNhap.Controls.Add(this.lblTen);
            this.pnlNhap.Controls.Add(this.txtMaSP);
            this.pnlNhap.Controls.Add(this.lblMa);
            this.pnlNhap.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlNhap.Location = new System.Drawing.Point(614, 50);
            this.pnlNhap.Name = "pnlNhap";
            this.pnlNhap.Size = new System.Drawing.Size(320, 471);
            this.pnlNhap.TabIndex = 1;
            // 
            // lblMa
            // 
            this.lblMa.Location = new System.Drawing.Point(10, 19);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(90, 24);
            this.lblMa.TabIndex = 0;
            this.lblMa.Text = "Mã SP";
            // 
            // txtMaSP
            // 
            this.txtMaSP.Location = new System.Drawing.Point(105, 17);
            this.txtMaSP.Name = "txtMaSP";
            this.txtMaSP.ReadOnly = true;
            this.txtMaSP.Size = new System.Drawing.Size(195, 25);
            this.txtMaSP.TabIndex = 1;
            // 
            // lblTen
            // 
            this.lblTen.Location = new System.Drawing.Point(10, 59);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(90, 24);
            this.lblTen.TabIndex = 2;
            this.lblTen.Text = "Tên SP";
            // 
            // txtTenSP
            // 
            this.txtTenSP.Location = new System.Drawing.Point(105, 57);
            this.txtTenSP.Name = "txtTenSP";
            this.txtTenSP.Size = new System.Drawing.Size(195, 25);
            this.txtTenSP.TabIndex = 3;
            // 
            // lblDanhMuc
            // 
            this.lblDanhMuc.Location = new System.Drawing.Point(10, 99);
            this.lblDanhMuc.Name = "lblDanhMuc";
            this.lblDanhMuc.Size = new System.Drawing.Size(90, 24);
            this.lblDanhMuc.TabIndex = 4;
            this.lblDanhMuc.Text = "Danh mục";
            // 
            // cboDanhMuc
            // 
            this.cboDanhMuc.Items.AddRange(new object[] { "Thời trang", "Phụ kiện", "Túi xách", "Khác" });
            this.cboDanhMuc.Location = new System.Drawing.Point(105, 97);
            this.cboDanhMuc.Name = "cboDanhMuc";
            this.cboDanhMuc.Size = new System.Drawing.Size(195, 25);
            this.cboDanhMuc.TabIndex = 5;
            // 
            // lblGia
            // 
            this.lblGia.Location = new System.Drawing.Point(10, 139);
            this.lblGia.Name = "lblGia";
            this.lblGia.Size = new System.Drawing.Size(90, 24);
            this.lblGia.TabIndex = 6;
            this.lblGia.Text = "Đơn giá";
            // 
            // numDonGia
            // 
            this.numDonGia.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numDonGia.Location = new System.Drawing.Point(105, 137);
            this.numDonGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            this.numDonGia.Name = "numDonGia";
            this.numDonGia.Size = new System.Drawing.Size(195, 25);
            this.numDonGia.TabIndex = 7;
            this.numDonGia.ThousandsSeparator = true;
            // 
            // lblTon
            // 
            this.lblTon.Location = new System.Drawing.Point(10, 179);
            this.lblTon.Name = "lblTon";
            this.lblTon.Size = new System.Drawing.Size(90, 24);
            this.lblTon.TabIndex = 8;
            this.lblTon.Text = "Tồn kho";
            // 
            // numTonKho
            // 
            this.numTonKho.Location = new System.Drawing.Point(105, 177);
            this.numTonKho.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.numTonKho.Name = "numTonKho";
            this.numTonKho.Size = new System.Drawing.Size(195, 25);
            this.numTonKho.TabIndex = 9;
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnThem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(10, 225);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(90, 36);
            this.btnThem.TabIndex = 10;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnSua.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSua.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(110, 225);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(90, 36);
            this.btnSua.TabIndex = 11;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Location = new System.Drawing.Point(210, 225);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(90, 36);
            this.btnXoa.TabIndex = 12;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLamMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLamMoi.Location = new System.Drawing.Point(10, 270);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(290, 36);
            this.btnLamMoi.TabIndex = 13;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.UseVisualStyleBackColor = true;
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // pnlTim
            // 
            this.pnlTim.BackColor = System.Drawing.Color.White;
            this.pnlTim.Controls.Add(this.txtTim);
            this.pnlTim.Controls.Add(this.lblTim);
            this.pnlTim.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTim.Location = new System.Drawing.Point(0, 0);
            this.pnlTim.Name = "pnlTim";
            this.pnlTim.Size = new System.Drawing.Size(934, 50);
            this.pnlTim.TabIndex = 2;
            // 
            // lblTim
            // 
            this.lblTim.Location = new System.Drawing.Point(10, 14);
            this.lblTim.Name = "lblTim";
            this.lblTim.Size = new System.Drawing.Size(80, 24);
            this.lblTim.TabIndex = 0;
            this.lblTim.Text = "Tìm kiếm:";
            // 
            // txtTim
            // 
            this.txtTim.Location = new System.Drawing.Point(90, 12);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(300, 25);
            this.txtTim.TabIndex = 1;
            this.txtTim.TextChanged += new System.EventHandler(this.txtTim_TextChanged);
            // 
            // frmSanPham
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(934, 521);
            this.Controls.Add(this.dgvSanPham);
            this.Controls.Add(this.pnlNhap);
            this.Controls.Add(this.pnlTim);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmSanPham";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý sản phẩm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.pnlNhap.ResumeLayout(false);
            this.pnlNhap.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTonKho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDonGia)).EndInit();
            this.pnlTim.ResumeLayout(false);
            this.pnlTim.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.Panel pnlNhap;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.NumericUpDown numTonKho;
        private System.Windows.Forms.Label lblTon;
        private System.Windows.Forms.NumericUpDown numDonGia;
        private System.Windows.Forms.Label lblGia;
        private System.Windows.Forms.ComboBox cboDanhMuc;
        private System.Windows.Forms.Label lblDanhMuc;
        private System.Windows.Forms.TextBox txtTenSP;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtMaSP;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.Panel pnlTim;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Label lblTim;
    }
}
