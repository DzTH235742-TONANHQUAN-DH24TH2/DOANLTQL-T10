using QuanLyCuaHangXeMayDien.Data;
using QuanLyCuaHangXeMayDien.Helpers;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class frmKhachHang : Form
    {
        // Khởi tạo kết nối cơ sở dữ liệu
        QLXMDDbContext context = new QLXMDDbContext();
        bool xuLyThem = false;
        int id;

        public frmKhachHang()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Hàm làm đẹp bảng dữ liệu theo phong cách hiện đại (Flat Design)
        /// </summary>
        private void FormatDataGrid()
        {
            // Cấu hình chung cho bảng
            dataGridView.BorderStyle = BorderStyle.None;
            dataGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView.GridColor = Color.FromArgb(230, 230, 230);
            dataGridView.BackgroundColor = Color.White;

            // Chỉnh Header (Tiêu đề cột)
            dataGridView.EnableHeadersVisualStyles = false;
            dataGridView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(238, 243, 250);
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView.ColumnHeadersHeight = 40;

            // Chỉnh các dòng dữ liệu
            dataGridView.RowTemplate.Height = 35;
            dataGridView.DefaultCellStyle.BackColor = Color.White;
            dataGridView.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            // Cấu hình khi chọn dòng
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 228, 240);
            dataGridView.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Ẩn cột tiêu đề hàng và tự động giãn đều các cột
            dataGridView.RowHeadersVisible = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        /// <summary>
        /// Quản lý trạng thái ẩn/hiện của các nút bấm và ô nhập liệu
        /// </summary>
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            FormatDataGrid(); // Gọi hàm làm đẹp giao diện bảng
            BatTatChucNang(false);
            dataGridView.AutoGenerateColumns = false;

            // Tải dữ liệu từ database
            var kh = context.KhachHangs.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = kh;

            // Liên kết dữ liệu (Data Binding) từ bảng lên các ô nhập liệu
            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bindingSource, "HoTen", false, DataSourceUpdateMode.Never);

            txtDienThoai.DataBindings.Clear();
            txtDienThoai.DataBindings.Add("Text", bindingSource, "DienThoai", false, DataSourceUpdateMode.Never);

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);

            dataGridView.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtHoVaTen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);

            if (dataGridView.CurrentRow != null && dataGridView.CurrentRow.Cells["ID"].Value != null)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên khách hàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                var kh = new KhachHang();
                kh.HoTen = txtHoVaTen.Text.Trim();
                kh.DienThoai = txtDienThoai.Text.Trim();
                kh.DiaChi = txtDiaChi.Text.Trim();
                context.KhachHangs.Add(kh);
                context.SaveChanges();
                LichSuHelper.GhiLog("Thêm khách hàng mới: " + kh.HoTen);
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                var kh = context.KhachHangs.Find(id);
                if (kh != null)
                {
                    kh.HoTen = txtHoVaTen.Text.Trim();
                    kh.DienThoai = txtDienThoai.Text.Trim();
                    kh.DiaChi = txtDiaChi.Text.Trim();
                    context.KhachHangs.Update(kh);
                    context.SaveChanges();
                    LichSuHelper.GhiLog("Cập nhật thông tin khách hàng: " + kh.HoTen);
                    MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            frmKhachHang_Load(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null && dataGridView.CurrentRow.Cells["ID"].Value != null)
            {
                if (MessageBox.Show("Xác nhận xóa khách hàng này khỏi hệ thống?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                    var kh = context.KhachHangs.Find(id);

                    if (kh != null)
                    {
                        context.KhachHangs.Remove(kh);
                        context.SaveChanges();
                        LichSuHelper.GhiLog("Xóa khách hàng: " + kh.HoTen);
                        MessageBox.Show("Đã xóa dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        frmKhachHang_Load(sender, e);
                    }
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmKhachHang_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Xử lý tìm kiếm khách hàng theo tên hoặc số điện thoại
        /// </summary>
        private void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                frmKhachHang_Load(sender, e); // Nếu rỗng thì nạp lại toàn bộ
            }
            else
            {
                // Lọc dữ liệu dựa trên từ khóa tìm kiếm
                var danhSachLoc = context.KhachHangs
                    .Where(kh => kh.HoTen.ToLower().Contains(tuKhoa) || kh.DienThoai.Contains(tuKhoa))
                    .ToList();

                BindingSource bindingSource = new BindingSource();
                bindingSource.DataSource = danhSachLoc;
                dataGridView.DataSource = bindingSource;
            }
        }
    }
}