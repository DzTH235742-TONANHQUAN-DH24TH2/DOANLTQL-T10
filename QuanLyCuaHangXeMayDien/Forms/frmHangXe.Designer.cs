namespace QuanLyCuaHangXeMayDien.Forms
{
    partial class frmHangXe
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
            panel2 = new Panel();
            btnHuyBo = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            txtTenHangXe = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            panel1 = new Panel();
            dataGridView = new DataGridView();
            lD = new DataGridViewTextBoxColumn();
            TenHang = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            panel2.SuspendLayout();
            groupBox2.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(panel2);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1277, 161);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông Tin Hãng";
            // 
            // panel2
            // 
            panel2.Controls.Add(btnHuyBo);
            panel2.Controls.Add(btnLuu);
            panel2.Controls.Add(btnXoa);
            panel2.Controls.Add(btnSua);
            panel2.Controls.Add(btnThem);
            panel2.Controls.Add(txtTenHangXe);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(116, 24);
            panel2.Name = "panel2";
            panel2.Size = new Size(997, 131);
            panel2.TabIndex = 0;
           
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
            btnHuyBo.Location = new Point(793, 72);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(82, 44);
            btnHuyBo.TabIndex = 35;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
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
            btnLuu.Location = new Point(630, 72);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(82, 44);
            btnLuu.TabIndex = 34;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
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
            btnXoa.Location = new Point(306, 73);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(82, 44);
            btnXoa.TabIndex = 33;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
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
            btnSua.Location = new Point(465, 72);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(82, 44);
            btnSua.TabIndex = 32;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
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
            btnThem.Location = new Point(143, 73);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(82, 44);
            btnThem.TabIndex = 31;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // txtTenHangXe
            // 
            txtTenHangXe.Location = new Point(312, 17);
            txtTenHangXe.Name = "txtTenHangXe";
            txtTenHangXe.Size = new Size(563, 31);
            txtTenHangXe.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(161, 20);
            label1.Name = "label1";
            label1.Size = new Size(119, 25);
            label1.TabIndex = 8;
            label1.Text = "Tên Hãng (*):";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(panel1);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            groupBox2.Location = new Point(0, 161);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1277, 289);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách loại sản phẩm";
            // 
            // panel1
            // 
            panel1.Controls.Add(dataGridView);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(1271, 259);
            panel1.TabIndex = 0;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { lD, TenHang });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(0, 0);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 62;
            dataGridView.Size = new Size(1271, 259);
            dataGridView.TabIndex = 1;
            // 
            // lD
            // 
            lD.HeaderText = "ID";
            lD.MinimumWidth = 8;
            lD.Name = "lD";
            // 
            // TenHang
            // 
            TenHang.DataPropertyName = "TenNhaSanXuat";
            TenHang.HeaderText = "Tên Hãng";
            TenHang.MinimumWidth = 8;
            TenHang.Name = "TenHang";
            // 
            // frmHangXe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1277, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmHangXe";
            Text = "Hãng Xe";
            Load += frmHangXe_Load;
            groupBox1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            groupBox2.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Panel panel2;
        private TextBox txtTenHangXe;
        private Label label1;
        private Panel panel1;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn lD;
        private DataGridViewTextBoxColumn TenHang;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
    }
}