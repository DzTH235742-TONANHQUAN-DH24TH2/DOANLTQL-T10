namespace QuanLyCuaHangXeMayDien.Forms
{
    partial class frmLoaiXe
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
            btnHuyBo = new Button();
            txtTenXe = new TextBox();
            btnLuu = new Button();
            label1 = new Label();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            groupBox2 = new GroupBox();
            panel2 = new Panel();
            dataGridView = new DataGridView();
            lD = new DataGridViewTextBoxColumn();
            TenXe = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.Control;
            groupBox1.Controls.Add(panel1);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1112, 161);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông Tin Xe";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(btnHuyBo);
            panel1.Controls.Add(txtTenXe);
            panel1.Controls.Add(btnLuu);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnXoa);
            panel1.Controls.Add(btnSua);
            panel1.Controls.Add(btnThem);
            panel1.Location = new Point(71, 30);
            panel1.Name = "panel1";
            panel1.Size = new Size(992, 114);
            panel1.TabIndex = 0;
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
            btnHuyBo.Location = new Point(646, 57);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(82, 43);
            btnHuyBo.TabIndex = 51;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
            // 
            // txtTenXe
            // 
            txtTenXe.Location = new Point(128, 9);
            txtTenXe.Name = "txtTenXe";
            txtTenXe.Size = new Size(824, 31);
            txtTenXe.TabIndex = 9;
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
            btnLuu.Location = new Point(549, 57);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(82, 43);
            btnLuu.TabIndex = 50;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 12);
            label1.Name = "label1";
            label1.Size = new Size(96, 25);
            label1.TabIndex = 8;
            label1.Text = "Tên Xe (*):";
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
            btnXoa.Location = new Point(356, 57);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(82, 43);
            btnXoa.TabIndex = 49;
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
            btnSua.Location = new Point(452, 57);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(82, 43);
            btnSua.TabIndex = 48;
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
            btnThem.Location = new Point(265, 57);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(82, 43);
            btnThem.TabIndex = 47;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.Control;
            groupBox2.Controls.Add(panel2);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 163);
            groupBox2.Location = new Point(0, 161);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1112, 289);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách Xe";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.Controls.Add(dataGridView);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 27);
            panel2.Name = "panel2";
            panel2.Size = new Size(1106, 259);
            panel2.TabIndex = 0;
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { lD, TenXe });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(0, 0);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 62;
            dataGridView.Size = new Size(1106, 259);
            dataGridView.TabIndex = 1;
            // 
            // lD
            // 
            lD.DataPropertyName = "ID";
            lD.HeaderText = "ID";
            lD.MinimumWidth = 8;
            lD.Name = "lD";
            // 
            // TenXe
            // 
            TenXe.DataPropertyName = "TenLoai";
            TenXe.HeaderText = "Tên Xe";
            TenXe.MinimumWidth = 8;
            TenXe.Name = "TenXe";
            // 
            // frmLoaiXe
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1112, 450);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmLoaiXe";
            Text = "Loại Xe";
            Load += frmLoaiXe_Load;
            groupBox1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private Panel panel1;
        private TextBox txtTenXe;
        private Label label1;
        private Panel panel2;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn lD;
        private DataGridViewTextBoxColumn TenXe;
        private Button btnHuyBo;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
    }
}