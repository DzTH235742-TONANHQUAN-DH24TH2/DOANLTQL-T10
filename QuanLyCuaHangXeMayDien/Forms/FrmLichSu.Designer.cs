namespace QuanLyCuaHangXeMayDien.Forms
{
    partial class FrmLichSu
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
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            panel1 = new Panel();
            dataGridView1 = new DataGridView();
            ThoiGian = new DataGridViewTextBoxColumn();
            NhanVien = new DataGridViewTextBoxColumn();
            QuyenHan = new DataGridViewTextBoxColumn();
            HanhDong = new DataGridViewTextBoxColumn();
            panel2 = new Panel();
            txtTimKiem = new TextBox();
            label4 = new Label();
            btnTim = new Button();
            btnXoa = new Button();
            panel3 = new Panel();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(dataGridView1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 83);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 461);
            panel1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ThoiGian, NhanVien, QuyenHan, HanhDong });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(800, 461);
            dataGridView1.TabIndex = 1;
            // 
            // ThoiGian
            // 
            ThoiGian.DataPropertyName = "ThoiGian";
            ThoiGian.HeaderText = "Thời Gian";
            ThoiGian.MinimumWidth = 8;
            ThoiGian.Name = "ThoiGian";
            // 
            // NhanVien
            // 
            NhanVien.DataPropertyName = "NhanVien";
            NhanVien.HeaderText = "Nhân Viên";
            NhanVien.MinimumWidth = 8;
            NhanVien.Name = "NhanVien";
            // 
            // QuyenHan
            // 
            QuyenHan.DataPropertyName = "QuyenHan";
            QuyenHan.HeaderText = "Quyền Hạng";
            QuyenHan.MinimumWidth = 8;
            QuyenHan.Name = "QuyenHan";
            // 
            // HanhDong
            // 
            HanhDong.DataPropertyName = "HanhDong";
            HanhDong.HeaderText = "HanhDong";
            HanhDong.MinimumWidth = 8;
            HanhDong.Name = "HanhDong";
            // 
            // panel2
            // 
            panel2.Controls.Add(txtTimKiem);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(btnTim);
            panel2.Controls.Add(btnXoa);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 394);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 150);
            panel2.TabIndex = 2;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(468, 69);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(308, 31);
            txtTimKiem.TabIndex = 40;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(468, 23);
            label4.Name = "label4";
            label4.Size = new Size(216, 25);
            label4.TabIndex = 39;
            label4.Text = "Nhập thông tin tìm kiếm :";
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
            btnTim.Location = new Point(346, 64);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(94, 43);
            btnTim.TabIndex = 38;
            btnTim.Text = "Tìm kiếm";
            btnTim.UseVisualStyleBackColor = false;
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
            btnXoa.Location = new Point(157, 64);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(82, 44);
            btnXoa.TabIndex = 37;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.Controls.Add(label1);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(800, 83);
            panel3.TabIndex = 3;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 163);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(207, 15);
            label1.Name = "label1";
            label1.Size = new Size(386, 48);
            label1.TabIndex = 2;
            label1.Text = "LỊCH SỬ HOẠT ĐỘNG";
            // 
            // FrmLichSu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 544);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panel3);
            Name = "FrmLichSu";
            Text = "FrmLichSu";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Panel panel1;
        private DataGridView dataGridView1;
        private Panel panel2;
        private TextBox txtTimKiem;
        private Label label4;
        private Button btnTim;
        private Button btnXoa;
        private DataGridViewTextBoxColumn ThoiGian;
        private DataGridViewTextBoxColumn NhanVien;
        private DataGridViewTextBoxColumn QuyenHan;
        private DataGridViewTextBoxColumn HanhDong;
        private Panel panel3;
        private Label label1;
    }
}