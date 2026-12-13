namespace QuanLyDonHangShopOnline
{
    partial class frmDonHang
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
            this.dgvDonHang = new System.Windows.Forms.DataGridView();
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.pnlThaoTac = new System.Windows.Forms.Panel();
            this.lblChiTiet = new System.Windows.Forms.Label();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.lblDoiTT = new System.Windows.Forms.Label();
            this.pnlTim = new System.Windows.Forms.Panel();
            this.btnTaoDon = new System.Windows.Forms.Button();
            this.cboLoc = new System.Windows.Forms.ComboBox();
            this.lblLoc = new System.Windows.Forms.Label();
            this.txtTim = new System.Windows.Forms.TextBox();
            this.lblTim = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonHang)).BeginInit();
            this.pnlDuoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            this.pnlThaoTac.SuspendLayout();
            this.pnlTim.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvDonHang
            // 
            this.dgvDonHang.AllowUserToAddRows = false;
            this.dgvDonHang.AllowUserToDeleteRows = false;
            this.dgvDonHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDonHang.BackgroundColor = System.Drawing.Color.White;
            this.dgvDonHang.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDonHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDonHang.Location = new System.Drawing.Point(0, 52);
            this.dgvDonHang.MultiSelect = false;
            this.dgvDonHang.Name = "dgvDonHang";
            this.dgvDonHang.ReadOnly = true;
            this.dgvDonHang.RowHeadersVisible = false;
            this.dgvDonHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonHang.Size = new System.Drawing.Size(984, 258);
            this.dgvDonHang.TabIndex = 0;
            this.dgvDonHang.SelectionChanged += new System.EventHandler(this.dgvDonHang_SelectionChanged);
            // 
            // pnlDuoi
            // 
            this.pnlDuoi.Controls.Add(this.dgvChiTiet);
            this.pnlDuoi.Controls.Add(this.pnlThaoTac);
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Location = new System.Drawing.Point(0, 310);
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Size = new System.Drawing.Size(984, 270);
            this.pnlDuoi.TabIndex = 1;
            // 
            // dgvChiTiet
            // 
            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AllowUserToDeleteRows = false;
            this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTiet.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvChiTiet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChiTiet.Location = new System.Drawing.Point(0, 50);
            this.dgvChiTiet.MultiSelect = false;
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersVisible = false;
            this.dgvChiTiet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTiet.Size = new System.Drawing.Size(984, 220);
            this.dgvChiTiet.TabIndex = 1;
            // 
            // pnlThaoTac
            // 
            this.pnlThaoTac.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlThaoTac.Controls.Add(this.lblChiTiet);
            this.pnlThaoTac.Controls.Add(this.btnXoa);
            this.pnlThaoTac.Controls.Add(this.btnCapNhat);
            this.pnlThaoTac.Controls.Add(this.cboTrangThai);
            this.pnlThaoTac.Controls.Add(this.lblDoiTT);
            this.pnlThaoTac.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlThaoTac.Location = new System.Drawing.Point(0, 0);
            this.pnlThaoTac.Name = "pnlThaoTac";
            this.pnlThaoTac.Size = new System.Drawing.Size(984, 50);
            this.pnlThaoTac.TabIndex = 0;
            // 
            // lblDoiTT
            // 
            this.lblDoiTT.Location = new System.Drawing.Point(10, 12);
            this.lblDoiTT.Name = "lblDoiTT";
            this.lblDoiTT.Size = new System.Drawing.Size(115, 24);
            this.lblDoiTT.TabIndex = 0;
            this.lblDoiTT.Text = "Đổi trạng thái:";
            // 
            // cboTrangThai
            // 
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Items.AddRange(new object[] { "Chờ xác nhận", "Đang giao", "Hoàn thành", "Đã hủy" });
            this.cboTrangThai.Location = new System.Drawing.Point(130, 11);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(160, 25);
            this.cboTrangThai.TabIndex = 1;
            // 
            // btnCapNhat
            // 
            this.btnCapNhat.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnCapNhat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCapNhat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapNhat.ForeColor = System.Drawing.Color.White;
            this.btnCapNhat.Location = new System.Drawing.Point(305, 7);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Size = new System.Drawing.Size(100, 36);
            this.btnCapNhat.TabIndex = 2;
            this.btnCapNhat.Text = "Cập nhật";
            this.btnCapNhat.UseVisualStyleBackColor = false;
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.Location = new System.Drawing.Point(415, 7);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 36);
            this.btnXoa.TabIndex = 3;
            this.btnXoa.Text = "Xóa đơn";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // lblChiTiet
            // 
            this.lblChiTiet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblChiTiet.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblChiTiet.Location = new System.Drawing.Point(780, 14);
            this.lblChiTiet.Name = "lblChiTiet";
            this.lblChiTiet.Size = new System.Drawing.Size(195, 24);
            this.lblChiTiet.TabIndex = 4;
            this.lblChiTiet.Text = "CHI TIẾT ĐƠN HÀNG";
            this.lblChiTiet.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlTim
            // 
            this.pnlTim.BackColor = System.Drawing.Color.White;
            this.pnlTim.Controls.Add(this.btnTaoDon);
            this.pnlTim.Controls.Add(this.cboLoc);
            this.pnlTim.Controls.Add(this.lblLoc);
            this.pnlTim.Controls.Add(this.txtTim);
            this.pnlTim.Controls.Add(this.lblTim);
            this.pnlTim.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTim.Location = new System.Drawing.Point(0, 0);
            this.pnlTim.Name = "pnlTim";
            this.pnlTim.Size = new System.Drawing.Size(984, 52);
            this.pnlTim.TabIndex = 2;
            // 
            // lblTim
            // 
            this.lblTim.Location = new System.Drawing.Point(10, 14);
            this.lblTim.Name = "lblTim";
            this.lblTim.Size = new System.Drawing.Size(135, 24);
            this.lblTim.TabIndex = 0;
            this.lblTim.Text = "Tìm (mã/tên/SĐT):";
            // 
            // txtTim
            // 
            this.txtTim.Location = new System.Drawing.Point(150, 12);
            this.txtTim.Name = "txtTim";
            this.txtTim.Size = new System.Drawing.Size(220, 25);
            this.txtTim.TabIndex = 1;
            this.txtTim.TextChanged += new System.EventHandler(this.txtTim_TextChanged);
            // 
            // lblLoc
            // 
            this.lblLoc.Location = new System.Drawing.Point(390, 14);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Size = new System.Drawing.Size(85, 24);
            this.lblLoc.TabIndex = 2;
            this.lblLoc.Text = "Trạng thái:";
            // 
            // cboLoc
            // 
            this.cboLoc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoc.Items.AddRange(new object[] { "Tất cả", "Chờ xác nhận", "Đang giao", "Hoàn thành", "Đã hủy" });
            this.cboLoc.Location = new System.Drawing.Point(480, 12);
            this.cboLoc.Name = "cboLoc";
            this.cboLoc.Size = new System.Drawing.Size(160, 25);
            this.cboLoc.TabIndex = 3;
            this.cboLoc.SelectedIndexChanged += new System.EventHandler(this.cboLoc_SelectedIndexChanged);
            // 
            // btnTaoDon
            // 
            this.btnTaoDon.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnTaoDon.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnTaoDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTaoDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaoDon.ForeColor = System.Drawing.Color.White;
            this.btnTaoDon.Location = new System.Drawing.Point(820, 8);
            this.btnTaoDon.Name = "btnTaoDon";
            this.btnTaoDon.Size = new System.Drawing.Size(150, 36);
            this.btnTaoDon.TabIndex = 4;
            this.btnTaoDon.Text = "➕ Tạo đơn mới";
            this.btnTaoDon.UseVisualStyleBackColor = false;
            this.btnTaoDon.Click += new System.EventHandler(this.btnTaoDon_Click);
            // 
            // frmDonHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(984, 580);
            this.Controls.Add(this.dgvDonHang);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.pnlTim);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmDonHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Quản lý đơn hàng";
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonHang)).EndInit();
            this.pnlDuoi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            this.pnlThaoTac.ResumeLayout(false);
            this.pnlTim.ResumeLayout(false);
            this.pnlTim.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.DataGridView dgvDonHang;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Panel pnlThaoTac;
        private System.Windows.Forms.Label lblChiTiet;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Label lblDoiTT;
        private System.Windows.Forms.Panel pnlTim;
        private System.Windows.Forms.Button btnTaoDon;
        private System.Windows.Forms.ComboBox cboLoc;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.TextBox txtTim;
        private System.Windows.Forms.Label lblTim;
    }
}
