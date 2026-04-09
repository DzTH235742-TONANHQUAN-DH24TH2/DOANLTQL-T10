namespace QuanLyCuaHangXeMayDien.Forms
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnLoaiXe = new Button();
            btnHangXe = new Button();
            btnKhachHang = new Button();
            btnNhanVien = new Button();
            btnThoat = new Button();
            panel1 = new Panel();
            btnLichSu = new Button();
            btnHoaDon = new Button();
            btnXeMayDien = new Button();
            panel2 = new Panel();
            label1 = new Label();
            pnlContent = new Panel();
            panelRight = new Panel();
            btnDangXuat = new Button();
            btnXem = new Button();
            panel3 = new Panel();
            label2 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panelRight.SuspendLayout();
            SuspendLayout();
            // 
            // btnLoaiXe
            // 
            btnLoaiXe.BackColor = Color.Azure;
            btnLoaiXe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLoaiXe.Location = new Point(-3, 96);
            btnLoaiXe.Name = "btnLoaiXe";
            btnLoaiXe.Size = new Size(181, 45);
            btnLoaiXe.TabIndex = 1;
            btnLoaiXe.Text = "Loại Xe";
            btnLoaiXe.UseVisualStyleBackColor = false;
            btnLoaiXe.Click += btnLoaiXe_Click;
            // 
            // btnHangXe
            // 
            btnHangXe.BackColor = Color.Azure;
            btnHangXe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHangXe.Location = new Point(-3, 165);
            btnHangXe.Name = "btnHangXe";
            btnHangXe.Size = new Size(181, 45);
            btnHangXe.TabIndex = 2;
            btnHangXe.Text = "Hãng Xe";
            btnHangXe.UseVisualStyleBackColor = false;
            btnHangXe.Click += btnHangXe_Click;
            // 
            // btnKhachHang
            // 
            btnKhachHang.BackColor = Color.Azure;
            btnKhachHang.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKhachHang.Location = new Point(-3, 234);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Size = new Size(181, 45);
            btnKhachHang.TabIndex = 3;
            btnKhachHang.Text = "Khách Hàng";
            btnKhachHang.UseVisualStyleBackColor = false;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.BackColor = Color.Azure;
            btnNhanVien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNhanVien.Location = new Point(-3, 303);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(181, 45);
            btnNhanVien.TabIndex = 4;
            btnNhanVien.Text = "Nhân Viên";
            btnNhanVien.UseVisualStyleBackColor = false;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.IndianRed;
            btnThoat.Dock = DockStyle.Bottom;
            btnThoat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThoat.ForeColor = Color.White;
            btnThoat.Location = new Point(0, 507);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(181, 45);
            btnThoat.TabIndex = 6;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.SteelBlue;
            panel1.Controls.Add(btnLichSu);
            panel1.Controls.Add(btnThoat);
            panel1.Controls.Add(btnHoaDon);
            panel1.Controls.Add(btnNhanVien);
            panel1.Controls.Add(btnKhachHang);
            panel1.Controls.Add(btnHangXe);
            panel1.Controls.Add(btnLoaiXe);
            panel1.Controls.Add(btnXeMayDien);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 79);
            panel1.Name = "panel1";
            panel1.Size = new Size(181, 552);
            panel1.TabIndex = 5;
            // 
            // btnLichSu
            // 
            btnLichSu.BackColor = Color.Azure;
            btnLichSu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLichSu.Location = new Point(0, 445);
            btnLichSu.Name = "btnLichSu";
            btnLichSu.Size = new Size(181, 45);
            btnLichSu.TabIndex = 7;
            btnLichSu.Text = "Lịch Sử";
            btnLichSu.UseVisualStyleBackColor = false;
            btnLichSu.Click += btnLichSu_Click;
            // 
            // btnHoaDon
            // 
            btnHoaDon.BackColor = Color.Azure;
            btnHoaDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHoaDon.Location = new Point(-3, 372);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(181, 45);
            btnHoaDon.TabIndex = 5;
            btnHoaDon.Text = "Hóa Đơn";
            btnHoaDon.UseVisualStyleBackColor = false;
            btnHoaDon.Click += btnHoaDon_Click;
            // 
            // btnXeMayDien
            // 
            btnXeMayDien.BackColor = Color.Azure;
            btnXeMayDien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXeMayDien.Location = new Point(0, 26);
            btnXeMayDien.Name = "btnXeMayDien";
            btnXeMayDien.Size = new Size(181, 45);
            btnXeMayDien.TabIndex = 0;
            btnXeMayDien.Text = "Xe Máy Điện";
            btnXeMayDien.UseVisualStyleBackColor = false;
            btnXeMayDien.Click += btnXeMayDien_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.SteelBlue;
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(884, 79);
            panel2.TabIndex = 6;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(884, 79);
            label1.TabIndex = 0;
            label1.Text = "ANTELOPE E-BIKE";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            pnlContent.BackgroundImage = Properties.Resources.VESPA_VOLTA_AO_BRASIL;
            pnlContent.BackgroundImageLayout = ImageLayout.Stretch;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(181, 79);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(522, 552);
            pnlContent.TabIndex = 7;
            // 
            // panelRight
            // 
            panelRight.BackColor = Color.SteelBlue;
            panelRight.Controls.Add(btnDangXuat);
            panelRight.Controls.Add(btnXem);
            panelRight.Controls.Add(panel3);
            panelRight.Controls.Add(label2);
            panelRight.Dock = DockStyle.Right;
            panelRight.Location = new Point(703, 79);
            panelRight.Name = "panelRight";
            panelRight.Size = new Size(181, 552);
            panelRight.TabIndex = 8;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.Azure;
            btnDangXuat.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnDangXuat.Location = new Point(6, 257);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(169, 47);
            btnDangXuat.TabIndex = 3;
            btnDangXuat.Text = "Đăng Xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnXem
            // 
            btnXem.BackColor = Color.Azure;
            btnXem.Font = new Font("Segoe UI", 8F, FontStyle.Bold, GraphicsUnit.Point, 163);
            btnXem.Location = new Point(6, 195);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(169, 43);
            btnXem.TabIndex = 2;
            btnXem.Text = "Đổi mật khẩu";
            btnXem.UseVisualStyleBackColor = false;
            btnXem.Click += btnXem_Click;
            // 
            // panel3
            // 
            panel3.BackgroundImage = Properties.Resources.account_circle_65dp_FFFFFF_FILL0_wght400_GRAD0_opsz48__1_;
            panel3.BackgroundImageLayout = ImageLayout.Stretch;
            panel3.Location = new Point(45, 26);
            panel3.Name = "panel3";
            panel3.Size = new Size(89, 86);
            panel3.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label2.ForeColor = Color.Azure;
            label2.Location = new Point(2, 124);
            label2.Name = "label2";
            label2.Size = new Size(179, 30);
            label2.TabIndex = 0;
            label2.Text = "Xin chào! admin";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(884, 631);
            Controls.Add(pnlContent);
            Controls.Add(panelRight);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Name = "frmMain";
            Text = "Trang Chủ";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panelRight.ResumeLayout(false);
            panelRight.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLoaiXe;
        private Button btnHangXe;
        private Button btnKhachHang;
        private Button btnNhanVien;
        private Button btnThoat;
        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Panel pnlContent;
        private Button btnXeMayDien;
        private Button btnHoaDon;

        // Khai báo Panel bên phải mới
        private Panel panelRight;
        private Label label2;
        private Panel panel3;
        private Button btnDangXuat;
        private Button btnXem;
        private Button btnLichSu;
    }
}