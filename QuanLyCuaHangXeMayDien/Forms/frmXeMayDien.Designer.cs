namespace QuanLyCuaHangXeMayDien.Forms
{
    partial class frmXeMayDien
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
            label6 = new Label();
            panel1 = new Panel();
            dgvXe = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            TenXe = new DataGridViewTextBoxColumn();
            LoaiXe = new DataGridViewTextBoxColumn();
            NhaSanXuat = new DataGridViewTextBoxColumn();
            DonGia = new DataGridViewTextBoxColumn();
            SoLuong = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            panel2 = new Panel();
            btnLamMoi = new Button();
            txtSoLuong = new TextBox();
            btnSua = new Button();
            label3 = new Label();
            btnXoa = new Button();
            btnThem = new Button();
            cmbLoaiXe = new ComboBox();
            cmbNhaSanXuat = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            txtDonGia = new TextBox();
            label2 = new Label();
            txtTenXe = new TextBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvXe).BeginInit();
            groupBox2.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(panel1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(922, 348);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Danh Sách Xe";
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label6.Location = new Point(379, 27);
            label6.Name = "label6";
            label6.Size = new Size(0, 38);
            label6.TabIndex = 1;
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.Controls.Add(dgvXe);
            panel1.Location = new Point(67, 77);
            panel1.Name = "panel1";
            panel1.Size = new Size(788, 210);
            panel1.TabIndex = 0;
            // 
            // dgvXe
            // 
            dgvXe.AllowUserToAddRows = false;
            dgvXe.AllowUserToDeleteRows = false;
            dgvXe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvXe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvXe.Columns.AddRange(new DataGridViewColumn[] { ID, TenXe, LoaiXe, NhaSanXuat, DonGia, SoLuong });
            dgvXe.Location = new Point(6, 3);
            dgvXe.MultiSelect = false;
            dgvXe.Name = "dgvXe";
            dgvXe.RowHeadersWidth = 62;
            dgvXe.Size = new Size(776, 204);
            dgvXe.TabIndex = 0;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "Mã Xe";
            ID.MinimumWidth = 8;
            ID.Name = "ID";
            // 
            // TenXe
            // 
            TenXe.DataPropertyName = "TenXe";
            TenXe.HeaderText = "Tên Xe";
            TenXe.MinimumWidth = 8;
            TenXe.Name = "TenXe";
            // 
            // LoaiXe
            // 
            LoaiXe.DataPropertyName = "LoaiXe";
            LoaiXe.HeaderText = "Loại Xe";
            LoaiXe.MinimumWidth = 8;
            LoaiXe.Name = "LoaiXe";
            // 
            // NhaSanXuat
            // 
            NhaSanXuat.DataPropertyName = "NhaSanXuat";
            NhaSanXuat.HeaderText = "Hãng Sản Xuất";
            NhaSanXuat.MinimumWidth = 8;
            NhaSanXuat.Name = "NhaSanXuat";
            // 
            // DonGia
            // 
            DonGia.DataPropertyName = "DonGia";
            DonGia.HeaderText = "Đơn Giá";
            DonGia.MinimumWidth = 8;
            DonGia.Name = "DonGia";
            // 
            // SoLuong
            // 
            SoLuong.DataPropertyName = "SoLuong";
            SoLuong.HeaderText = "Số lượng";
            SoLuong.MinimumWidth = 8;
            SoLuong.Name = "SoLuong";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.Control;
            groupBox2.Controls.Add(panel2);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 348);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(922, 272);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin xe";
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top;
            panel2.Controls.Add(btnLamMoi);
            panel2.Controls.Add(txtSoLuong);
            panel2.Controls.Add(btnSua);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(btnXoa);
            panel2.Controls.Add(btnThem);
            panel2.Controls.Add(cmbLoaiXe);
            panel2.Controls.Add(cmbNhaSanXuat);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txtDonGia);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(txtTenXe);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(15, 27);
            panel2.Name = "panel2";
            panel2.Size = new Size(895, 187);
            panel2.TabIndex = 5;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(767, 86);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(112, 34);
            btnLamMoi.TabIndex = 25;
            btnLamMoi.Text = "Làm Mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(98, 142);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(156, 31);
            txtSoLuong.TabIndex = 4;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(649, 87);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(112, 34);
            btnSua.TabIndex = 24;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 138);
            label3.Name = "label3";
            label3.Size = new Size(93, 25);
            label3.TabIndex = 3;
            label3.Text = "Số Lượng:";
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(767, 30);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(112, 34);
            btnXoa.TabIndex = 23;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(649, 30);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(112, 34);
            btnThem.TabIndex = 22;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // cmbLoaiXe
            // 
            cmbLoaiXe.FormattingEnabled = true;
            cmbLoaiXe.Location = new Point(391, 88);
            cmbLoaiXe.Name = "cmbLoaiXe";
            cmbLoaiXe.Size = new Size(182, 33);
            cmbLoaiXe.TabIndex = 21;
            // 
            // cmbNhaSanXuat
            // 
            cmbNhaSanXuat.FormattingEnabled = true;
            cmbNhaSanXuat.Location = new Point(391, 31);
            cmbNhaSanXuat.Name = "cmbNhaSanXuat";
            cmbNhaSanXuat.Size = new Size(182, 33);
            cmbNhaSanXuat.TabIndex = 20;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(301, 39);
            label5.Name = "label5";
            label5.Size = new Size(84, 25);
            label5.TabIndex = 19;
            label5.Text = "Hãng Xe:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(312, 92);
            label4.Name = "label4";
            label4.Size = new Size(73, 25);
            label4.TabIndex = 18;
            label4.Text = "Loại Xe:";
            // 
            // txtDonGia
            // 
            txtDonGia.Location = new Point(98, 89);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(156, 31);
            txtDonGia.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 92);
            label2.Name = "label2";
            label2.Size = new Size(80, 25);
            label2.TabIndex = 16;
            label2.Text = "Đơn Giá:";
            // 
            // txtTenXe
            // 
            txtTenXe.Location = new Point(98, 32);
            txtTenXe.Name = "txtTenXe";
            txtTenXe.Size = new Size(156, 31);
            txtTenXe.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 35);
            label1.Name = "label1";
            label1.Size = new Size(67, 25);
            label1.TabIndex = 14;
            label1.Text = "Tên Xe:";
            // 
            // frmXeMayDien
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(922, 620);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmXeMayDien";
            Text = "frmXeMayDien";
            Load += FrmXeMayDien_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvXe).EndInit();
            groupBox2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Panel panel1;
        private DataGridView dgvXe;
        private GroupBox groupBox2;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn TenXe;
        private DataGridViewTextBoxColumn LoaiXe;
        private DataGridViewTextBoxColumn NhaSanXuat;
        private DataGridViewTextBoxColumn DonGia;
        private DataGridViewTextBoxColumn SoLuong;
        private TextBox txtSoLuong;
        private Label label3;
        private Panel panel2;
        private Button btnLamMoi;
        private Button btnSua;
        private Button btnXoa;
        private Button btnThem;
        private ComboBox cmbLoaiXe;
        private ComboBox cmbNhaSanXuat;
        private Label label5;
        private Label label4;
        private TextBox txtDonGia;
        private Label label2;
        private TextBox txtTenXe;
        private Label label1;
        private Label label6;
    }
}