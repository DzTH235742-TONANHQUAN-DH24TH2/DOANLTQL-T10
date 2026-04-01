namespace QuanLyCuaHangXeMayDien.Forms
{
    partial class frmNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            panel1 = new Panel();
            txtTimKiem = new TextBox();
            label7 = new Label();
            btnTim = new Button();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            cboQuyenHan = new ComboBox();
            txtMatKhau = new TextBox();
            txtTenDangNhap = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            txtDiaChi = new TextBox();
            txtDienThoai = new TextBox();
            label2 = new Label();
            txtHoVaTen = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            panel2 = new Panel();
            dataGridView = new DataGridView();
            lD = new DataGridViewTextBoxColumn();
            HoVaTen = new DataGridViewTextBoxColumn();
            DiaChi = new DataGridViewTextBoxColumn();
            SoDienThoai = new DataGridViewTextBoxColumn();
            TenDangNhap = new DataGridViewTextBoxColumn();
            QuyenHang = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(panel1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1068, 322);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông Tin Nhân Viên";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.Controls.Add(txtTimKiem);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(btnTim);
            panel1.Controls.Add(btnHuyBo);
            panel1.Controls.Add(btnLuu);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(btnThem);
            panel1.Controls.Add(cboQuyenHan);
            panel1.Controls.Add(txtMatKhau);
            panel1.Controls.Add(txtTenDangNhap);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtDiaChi);
            panel1.Controls.Add(txtDienThoai);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtHoVaTen);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 42);
            panel1.Name = "panel1";
            panel1.Size = new Size(1013, 253);
            panel1.TabIndex = 0;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(693, 205);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(308, 31);
            txtTimKiem.TabIndex = 49;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(693, 168);
            label7.Name = "label7";
            label7.Size = new Size(226, 25);
            label7.TabIndex = 48;
            label7.Text = "Nhập thông tin tìm kiếm :";
            // 
            // btnTim
            // 
            btnTim.BackColor = Color.SteelBlue;
            btnTim.Cursor = Cursors.Hand;
            btnTim.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btnTim.FlatAppearance.BorderSize = 0;
            btnTim.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
            btnTim.FlatAppearance.MouseOverBackColor = Color.LightSkyBlue;
            btnTim.FlatStyle = FlatStyle.Flat;
            btnTim.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnTim.ForeColor = SystemColors.ButtonHighlight;
            btnTim.Location = new Point(593, 198);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(94, 43);
            btnTim.TabIndex = 47;
            btnTim.Text = "Tìm kiếm";
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click;
            // 
            // btnHuyBo
            // 
            btnHuyBo.BackColor = Color.SteelBlue;
            btnHuyBo.Cursor = Cursors.Hand;
            btnHuyBo.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btnHuyBo.FlatAppearance.BorderSize = 0;
            btnHuyBo.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
            btnHuyBo.FlatAppearance.MouseOverBackColor = Color.LightSkyBlue;
            btnHuyBo.FlatStyle = FlatStyle.Flat;
            btnHuyBo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHuyBo.ForeColor = SystemColors.ButtonHighlight;
            btnHuyBo.Location = new Point(405, 198);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(82, 43);
            btnHuyBo.TabIndex = 46;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.SteelBlue;
            btnLuu.Cursor = Cursors.Hand;
            btnLuu.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
            btnLuu.FlatAppearance.MouseOverBackColor = Color.LightSkyBlue;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLuu.ForeColor = SystemColors.ButtonHighlight;
            btnLuu.Location = new Point(308, 198);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(82, 43);
            btnLuu.TabIndex = 45;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.SteelBlue;
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
            btnXoa.FlatAppearance.MouseOverBackColor = Color.LightSkyBlue;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnXoa.ForeColor = SystemColors.ButtonHighlight;
            btnXoa.Location = new Point(115, 198);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(82, 43);
            btnXoa.TabIndex = 44;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.SteelBlue;
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
            btnSua.FlatAppearance.MouseOverBackColor = Color.LightSkyBlue;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSua.ForeColor = SystemColors.ButtonHighlight;
            btnSua.Location = new Point(211, 198);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(82, 43);
            btnSua.TabIndex = 43;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.SteelBlue;
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatAppearance.MouseDownBackColor = Color.RoyalBlue;
            btnThem.FlatAppearance.MouseOverBackColor = Color.LightSkyBlue;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThem.ForeColor = SystemColors.ButtonHighlight;
            btnThem.Location = new Point(24, 198);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(82, 43);
            btnThem.TabIndex = 42;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // cboQuyenHan
            // 
            cboQuyenHan.FormattingEnabled = true;
            cboQuyenHan.Items.AddRange(new object[] { "Quản Lý", "Nhân Viên" });
            cboQuyenHan.Location = new Point(493, 99);
            cboQuyenHan.Name = "cboQuyenHan";
            cboQuyenHan.Size = new Size(236, 33);
            cboQuyenHan.TabIndex = 41;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(493, 61);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(236, 31);
            txtMatKhau.TabIndex = 40;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(493, 21);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(236, 31);
            txtTenDangNhap.TabIndex = 39;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(373, 98);
            label6.Name = "label6";
            label6.Size = new Size(109, 25);
            label6.TabIndex = 38;
            label6.Text = "Quyền Hạn:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(391, 58);
            label5.Name = "label5";
            label5.Size = new Size(100, 25);
            label5.TabIndex = 37;
            label5.Text = "Mật Khẩu: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(344, 23);
            label4.Name = "label4";
            label4.Size = new Size(148, 25);
            label4.TabIndex = 36;
            label4.Text = "Tên Đăng Nhập: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 98);
            label3.Name = "label3";
            label3.Size = new Size(74, 25);
            label3.TabIndex = 32;
            label3.Text = "Địa Chỉ:";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(102, 98);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(223, 31);
            txtDiaChi.TabIndex = 31;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(102, 58);
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(223, 31);
            txtDienThoai.TabIndex = 30;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(2, 58);
            label2.Name = "label2";
            label2.Size = new Size(110, 25);
            label2.TabIndex = 29;
            label2.Text = "Điện Thoại: ";
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Location = new Point(102, 24);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(223, 31);
            txtHoVaTen.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(2, 27);
            label1.Name = "label1";
            label1.Size = new Size(102, 25);
            label1.TabIndex = 21;
            label1.Text = "Họ và Tên :";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.White;
            groupBox2.Controls.Add(panel2);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 322);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1068, 394);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách Nhân Viên";
            // 
            // panel2
            // 
            panel2.Controls.Add(dataGridView);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 27);
            panel2.Name = "panel2";
            panel2.Size = new Size(1062, 364);
            panel2.TabIndex = 0;
            // 
            // dataGridView
            // 
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { lD, HoVaTen, DiaChi, SoDienThoai, TenDangNhap, QuyenHang });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(0, 0);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 62;
            dataGridView.Size = new Size(1062, 364);
            dataGridView.TabIndex = 1;
            // 
            // lD
            // 
            lD.DataPropertyName = "ID";
            lD.HeaderText = "ID";
            lD.MinimumWidth = 8;
            lD.Name = "lD";
            // 
            // HoVaTen
            // 
            HoVaTen.DataPropertyName = "HoTen";
            HoVaTen.HeaderText = "Họ Tên";
            HoVaTen.MinimumWidth = 8;
            HoVaTen.Name = "HoVaTen";
            // 
            // DiaChi
            // 
            DiaChi.DataPropertyName = "DiaChi";
            DiaChi.HeaderText = "Địa Chỉ";
            DiaChi.MinimumWidth = 8;
            DiaChi.Name = "DiaChi";
            // 
            // SoDienThoai
            // 
            SoDienThoai.DataPropertyName = "DienThoai";
            SoDienThoai.HeaderText = "Số Điện Thoại";
            SoDienThoai.MinimumWidth = 8;
            SoDienThoai.Name = "SoDienThoai";
            // 
            // TenDangNhap
            // 
            TenDangNhap.DataPropertyName = "TenDangNhap";
            TenDangNhap.HeaderText = "Tên Đăng Nhập";
            TenDangNhap.MinimumWidth = 8;
            TenDangNhap.Name = "TenDangNhap";
            // 
            // QuyenHang
            // 
            QuyenHang.DataPropertyName = "QuyenHan";
            QuyenHang.HeaderText = "Quyền Hạng";
            QuyenHang.MinimumWidth = 8;
            QuyenHang.Name = "QuyenHang";
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1068, 716);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmNhanVien";
            Text = "Nhân Viên";
            Load += frmNhanVien_Load;
            groupBox1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Panel panel1;
        private ComboBox cboQuyenHan;
        private TextBox txtMatKhau;
        private TextBox txtTenDangNhap;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtDiaChi;
        private TextBox txtDienThoai;
        private Label label2;
        private TextBox txtHoVaTen;
        private Label label1;
        private Panel panel2;
        private DataGridView dataGridView;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private TextBox txtTimKiem;
        private Label label7;
        private Button btnTim;
        private DataGridViewTextBoxColumn lD;
        private DataGridViewTextBoxColumn HoVaTen;
        private DataGridViewTextBoxColumn DiaChi;
        private DataGridViewTextBoxColumn SoDienThoai;
        private DataGridViewTextBoxColumn TenDangNhap;
        private DataGridViewTextBoxColumn QuyenHang;
    }
}