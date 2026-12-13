namespace QuanLyDonHangShopOnline
{
    partial class Form1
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnTaoDon = new System.Windows.Forms.Button();
            this.btnDonHang = new System.Windows.Forms.Button();
            this.btnSanPham = new System.Windows.Forms.Button();
            this.flpThongKe = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCard1 = new System.Windows.Forms.Panel();
            this.lblSP = new System.Windows.Forms.Label();
            this.lblCard1 = new System.Windows.Forms.Label();
            this.pnlCard2 = new System.Windows.Forms.Panel();
            this.lblDon = new System.Windows.Forms.Label();
            this.lblCard2 = new System.Windows.Forms.Label();
            this.pnlCard3 = new System.Windows.Forms.Panel();
            this.lblCho = new System.Windows.Forms.Label();
            this.lblCard3 = new System.Windows.Forms.Label();
            this.pnlCard4 = new System.Windows.Forms.Panel();
            this.lblDT = new System.Windows.Forms.Label();
            this.lblCard4 = new System.Windows.Forms.Label();
            this.lblGanDay = new System.Windows.Forms.Label();
            this.dgvGanDay = new System.Windows.Forms.DataGridView();
            this.pnlMenu.SuspendLayout();
            this.flpThongKe.SuspendLayout();
            this.pnlCard1.SuspendLayout();
            this.pnlCard2.SuspendLayout();
            this.pnlCard3.SuspendLayout();
            this.pnlCard4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGanDay)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.lblTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.White;
            this.lblTieuDe.Location = new System.Drawing.Point(0, 0);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(934, 70);
            this.lblTieuDe.TabIndex = 4;
            this.lblTieuDe.Text = "🛒  QUẢN LÝ ĐƠN HÀNG SHOP ONLINE";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.White;
            this.pnlMenu.Controls.Add(this.btnThoat);
            this.pnlMenu.Controls.Add(this.btnTaoDon);
            this.pnlMenu.Controls.Add(this.btnDonHang);
            this.pnlMenu.Controls.Add(this.btnSanPham);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMenu.Location = new System.Drawing.Point(0, 70);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(934, 64);
            this.pnlMenu.TabIndex = 3;
            // 
            // btnThoat
            // 
            this.btnThoat.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnThoat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.Location = new System.Drawing.Point(810, 14);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(100, 36);
            this.btnThoat.TabIndex = 3;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnTaoDon
            // 
            this.btnTaoDon.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnTaoDon.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTaoDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaoDon.ForeColor = System.Drawing.Color.White;
            this.btnTaoDon.Location = new System.Drawing.Point(415, 14);
            this.btnTaoDon.Name = "btnTaoDon";
            this.btnTaoDon.Size = new System.Drawing.Size(160, 36);
            this.btnTaoDon.TabIndex = 2;
            this.btnTaoDon.Text = "➕ Tạo đơn mới";
            this.btnTaoDon.UseVisualStyleBackColor = false;
            this.btnTaoDon.Click += new System.EventHandler(this.btnTaoDon_Click);
            // 
            // btnDonHang
            // 
            this.btnDonHang.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnDonHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDonHang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDonHang.ForeColor = System.Drawing.Color.White;
            this.btnDonHang.Location = new System.Drawing.Point(215, 14);
            this.btnDonHang.Name = "btnDonHang";
            this.btnDonHang.Size = new System.Drawing.Size(190, 36);
            this.btnDonHang.TabIndex = 1;
            this.btnDonHang.Text = "📋 Quản lý đơn hàng";
            this.btnDonHang.UseVisualStyleBackColor = false;
            this.btnDonHang.Click += new System.EventHandler(this.btnDonHang_Click);
            // 
            // btnSanPham
            // 
            this.btnSanPham.BackColor = System.Drawing.Color.FromArgb(0, 121, 107);
            this.btnSanPham.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSanPham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSanPham.ForeColor = System.Drawing.Color.White;
            this.btnSanPham.Location = new System.Drawing.Point(15, 14);
            this.btnSanPham.Name = "btnSanPham";
            this.btnSanPham.Size = new System.Drawing.Size(190, 36);
            this.btnSanPham.TabIndex = 0;
            this.btnSanPham.Text = "📦 Quản lý sản phẩm";
            this.btnSanPham.UseVisualStyleBackColor = false;
            this.btnSanPham.Click += new System.EventHandler(this.btnSanPham_Click);
            // 
            // flpThongKe
            // 
            this.flpThongKe.Controls.Add(this.pnlCard1);
            this.flpThongKe.Controls.Add(this.pnlCard2);
            this.flpThongKe.Controls.Add(this.pnlCard3);
            this.flpThongKe.Controls.Add(this.pnlCard4);
            this.flpThongKe.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpThongKe.Location = new System.Drawing.Point(0, 134);
            this.flpThongKe.Name = "flpThongKe";
            this.flpThongKe.Padding = new System.Windows.Forms.Padding(10);
            this.flpThongKe.Size = new System.Drawing.Size(934, 100);
            this.flpThongKe.TabIndex = 2;
            // 
            // pnlCard1
            // 
            this.pnlCard1.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlCard1.Controls.Add(this.lblSP);
            this.pnlCard1.Controls.Add(this.lblCard1);
            this.pnlCard1.Location = new System.Drawing.Point(15, 15);
            this.pnlCard1.Margin = new System.Windows.Forms.Padding(5);
            this.pnlCard1.Name = "pnlCard1";
            this.pnlCard1.Size = new System.Drawing.Size(200, 78);
            this.pnlCard1.TabIndex = 0;
            // 
            // lblSP
            // 
            this.lblSP.AutoSize = true;
            this.lblSP.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblSP.ForeColor = System.Drawing.Color.White;
            this.lblSP.Location = new System.Drawing.Point(10, 30);
            this.lblSP.Name = "lblSP";
            this.lblSP.Size = new System.Drawing.Size(30, 32);
            this.lblSP.TabIndex = 1;
            this.lblSP.Text = "0";
            // 
            // lblCard1
            // 
            this.lblCard1.AutoSize = true;
            this.lblCard1.ForeColor = System.Drawing.Color.White;
            this.lblCard1.Location = new System.Drawing.Point(10, 8);
            this.lblCard1.Name = "lblCard1";
            this.lblCard1.Size = new System.Drawing.Size(70, 19);
            this.lblCard1.TabIndex = 0;
            this.lblCard1.Text = "Sản phẩm";
            // 
            // pnlCard2
            // 
            this.pnlCard2.BackColor = System.Drawing.Color.DarkOrange;
            this.pnlCard2.Controls.Add(this.lblDon);
            this.pnlCard2.Controls.Add(this.lblCard2);
            this.pnlCard2.Location = new System.Drawing.Point(225, 15);
            this.pnlCard2.Margin = new System.Windows.Forms.Padding(5);
            this.pnlCard2.Name = "pnlCard2";
            this.pnlCard2.Size = new System.Drawing.Size(200, 78);
            this.pnlCard2.TabIndex = 1;
            // 
            // lblDon
            // 
            this.lblDon.AutoSize = true;
            this.lblDon.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblDon.ForeColor = System.Drawing.Color.White;
            this.lblDon.Location = new System.Drawing.Point(10, 30);
            this.lblDon.Name = "lblDon";
            this.lblDon.Size = new System.Drawing.Size(30, 32);
            this.lblDon.TabIndex = 1;
            this.lblDon.Text = "0";
            // 
            // lblCard2
            // 
            this.lblCard2.AutoSize = true;
            this.lblCard2.ForeColor = System.Drawing.Color.White;
            this.lblCard2.Location = new System.Drawing.Point(10, 8);
            this.lblCard2.Name = "lblCard2";
            this.lblCard2.Size = new System.Drawing.Size(100, 19);
            this.lblCard2.TabIndex = 0;
            this.lblCard2.Text = "Tổng đơn hàng";
            // 
            // pnlCard3
            // 
            this.pnlCard3.BackColor = System.Drawing.Color.Firebrick;
            this.pnlCard3.Controls.Add(this.lblCho);
            this.pnlCard3.Controls.Add(this.lblCard3);
            this.pnlCard3.Location = new System.Drawing.Point(435, 15);
            this.pnlCard3.Margin = new System.Windows.Forms.Padding(5);
            this.pnlCard3.Name = "pnlCard3";
            this.pnlCard3.Size = new System.Drawing.Size(200, 78);
            this.pnlCard3.TabIndex = 2;
            // 
            // lblCho
            // 
            this.lblCho.AutoSize = true;
            this.lblCho.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCho.ForeColor = System.Drawing.Color.White;
            this.lblCho.Location = new System.Drawing.Point(10, 30);
            this.lblCho.Name = "lblCho";
            this.lblCho.Size = new System.Drawing.Size(30, 32);
            this.lblCho.TabIndex = 1;
            this.lblCho.Text = "0";
            // 
            // lblCard3
            // 
            this.lblCard3.AutoSize = true;
            this.lblCard3.ForeColor = System.Drawing.Color.White;
            this.lblCard3.Location = new System.Drawing.Point(10, 8);
            this.lblCard3.Name = "lblCard3";
            this.lblCard3.Size = new System.Drawing.Size(130, 19);
            this.lblCard3.TabIndex = 0;
            this.lblCard3.Text = "Đơn chờ xác nhận";
            // 
            // pnlCard4
            // 
            this.pnlCard4.BackColor = System.Drawing.Color.SeaGreen;
            this.pnlCard4.Controls.Add(this.lblDT);
            this.pnlCard4.Controls.Add(this.lblCard4);
            this.pnlCard4.Location = new System.Drawing.Point(645, 15);
            this.pnlCard4.Margin = new System.Windows.Forms.Padding(5);
            this.pnlCard4.Name = "pnlCard4";
            this.pnlCard4.Size = new System.Drawing.Size(260, 78);
            this.pnlCard4.TabIndex = 3;
            // 
            // lblDT
            // 
            this.lblDT.AutoSize = true;
            this.lblDT.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblDT.ForeColor = System.Drawing.Color.White;
            this.lblDT.Location = new System.Drawing.Point(10, 30);
            this.lblDT.Name = "lblDT";
            this.lblDT.Size = new System.Drawing.Size(60, 32);
            this.lblDT.TabIndex = 1;
            this.lblDT.Text = "0 đ";
            // 
            // lblCard4
            // 
            this.lblCard4.AutoSize = true;
            this.lblCard4.ForeColor = System.Drawing.Color.White;
            this.lblCard4.Location = new System.Drawing.Point(10, 8);
            this.lblCard4.Name = "lblCard4";
            this.lblCard4.Size = new System.Drawing.Size(190, 19);
            this.lblCard4.TabIndex = 0;
            this.lblCard4.Text = "Doanh thu (đã hoàn thành)";
            // 
            // lblGanDay
            // 
            this.lblGanDay.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblGanDay.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblGanDay.Location = new System.Drawing.Point(0, 234);
            this.lblGanDay.Name = "lblGanDay";
            this.lblGanDay.Padding = new System.Windows.Forms.Padding(10, 6, 0, 0);
            this.lblGanDay.Size = new System.Drawing.Size(934, 32);
            this.lblGanDay.TabIndex = 1;
            this.lblGanDay.Text = "Đơn hàng gần đây";
            // 
            // dgvGanDay
            // 
            this.dgvGanDay.AllowUserToAddRows = false;
            this.dgvGanDay.AllowUserToDeleteRows = false;
            this.dgvGanDay.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGanDay.BackgroundColor = System.Drawing.Color.White;
            this.dgvGanDay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvGanDay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvGanDay.Location = new System.Drawing.Point(0, 266);
            this.dgvGanDay.MultiSelect = false;
            this.dgvGanDay.Name = "dgvGanDay";
            this.dgvGanDay.ReadOnly = true;
            this.dgvGanDay.RowHeadersVisible = false;
            this.dgvGanDay.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGanDay.Size = new System.Drawing.Size(934, 295);
            this.dgvGanDay.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(934, 561);
            this.Controls.Add(this.dgvGanDay);
            this.Controls.Add(this.lblGanDay);
            this.Controls.Add(this.flpThongKe);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý đơn hàng - Shop Online";
            this.pnlMenu.ResumeLayout(false);
            this.flpThongKe.ResumeLayout(false);
            this.pnlCard1.ResumeLayout(false);
            this.pnlCard1.PerformLayout();
            this.pnlCard2.ResumeLayout(false);
            this.pnlCard2.PerformLayout();
            this.pnlCard3.ResumeLayout(false);
            this.pnlCard3.PerformLayout();
            this.pnlCard4.ResumeLayout(false);
            this.pnlCard4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGanDay)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnTaoDon;
        private System.Windows.Forms.Button btnDonHang;
        private System.Windows.Forms.Button btnSanPham;
        private System.Windows.Forms.FlowLayoutPanel flpThongKe;
        private System.Windows.Forms.Panel pnlCard1;
        private System.Windows.Forms.Label lblSP;
        private System.Windows.Forms.Label lblCard1;
        private System.Windows.Forms.Panel pnlCard2;
        private System.Windows.Forms.Label lblDon;
        private System.Windows.Forms.Label lblCard2;
        private System.Windows.Forms.Panel pnlCard3;
        private System.Windows.Forms.Label lblCho;
        private System.Windows.Forms.Label lblCard3;
        private System.Windows.Forms.Panel pnlCard4;
        private System.Windows.Forms.Label lblDT;
        private System.Windows.Forms.Label lblCard4;
        private System.Windows.Forms.Label lblGanDay;
        private System.Windows.Forms.DataGridView dgvGanDay;
    }
}
