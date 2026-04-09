using System;
using System.Linq;
using System.Windows.Forms;
using QuanLyCuaHangXeMayDien.Data;
using QuanLyCuaHangXeMayDien.Helpers;

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class frmNhanVien : Form
    {
        QLXMDDbContext context = new QLXMDDbContext();
        bool xuLyThem = false;
        int id;

        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            txtTenDangNhap.Enabled = giaTri;
            txtMatKhau.Enabled = giaTri;
            cboQuyenHan.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            UIHelper.FormatDataGrid(dataGridView);

            BatTatChucNang(false);
            dataGridView.AutoGenerateColumns = false;

            if (cboQuyenHan.Items.Count == 0)
            {
                cboQuyenHan.Items.Add("Quản lý");
                cboQuyenHan.Items.Add("Nhân viên");
            }

            LoadData();
        }

        private void LoadData()
        {
            // Dùng Select để "chế biến" lại dữ liệu trước khi đẩy lên bảng
            var nvList = context.NhanViens.Select(nv => new
            {
                ID = nv.ID,
                HoTen = nv.HoTen,
                DiaChi = nv.DiaChi,
                DienThoai = nv.DienThoai,
                TenDangNhap = nv.TenDangNhap,
                // Dịch QuyenHan từ Bool sang String ngay tại đây
                QuyenHan = nv.QuyenHan ? "Quản lý" : "Nhân viên"
            }).ToList();

            dataGridView.AutoGenerateColumns = false; // Tắt tự động tạo cột thừa

            // Đảm bảo tên DataPropertyName của các cột ngoài Design khớp với các chữ bên trên (HoTen, DiaChi, DienThoai...)
            dataGridView.DataSource = nvList;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.SelectedIndex = -1;
            txtHoVaTen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null || dataGridView.CurrentRow.Cells[0].Value == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            xuLyThem = false;
            BatTatChucNang(true);

            // Dùng Cells[0] thay vì Cells["ID"] để fix triệt để lỗi văng app
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value.ToString());

            // Tải thông tin của nhân viên được chọn lên các ô nhập liệu
            var nv = context.NhanViens.Find(id);
            if (nv != null)
            {
                txtHoVaTen.Text = nv.HoTen;
                txtDienThoai.Text = nv.DienThoai;
                txtDiaChi.Text = nv.DiaChi;
                txtTenDangNhap.Text = nv.TenDangNhap;
                txtMatKhau.Text = nv.MatKhau;
                cboQuyenHan.Text = nv.QuyenHan ? "Quản lý" : "Nhân viên";
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text) || string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ Tên và Tên Đăng Nhập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                var nv = new NhanVien();
                nv.HoTen = txtHoVaTen.Text.Trim();
                nv.DienThoai = txtDienThoai.Text.Trim();
                nv.DiaChi = txtDiaChi.Text.Trim();
                nv.TenDangNhap = txtTenDangNhap.Text.Trim();
                nv.MatKhau = txtMatKhau.Text.Trim();
                nv.QuyenHan = (cboQuyenHan.Text.Trim() == "Quản lý");

                context.NhanViens.Add(nv);
                context.SaveChanges();
                LichSuHelper.GhiLog("Thêm nhân viên mới: " + nv.HoTen);
                MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                var nv = context.NhanViens.Find(id);
                if (nv != null)
                {
                    nv.HoTen = txtHoVaTen.Text.Trim();
                    nv.DienThoai = txtDienThoai.Text.Trim();
                    nv.DiaChi = txtDiaChi.Text.Trim();
                    nv.TenDangNhap = txtTenDangNhap.Text.Trim();

                    if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                    {
                        nv.MatKhau = txtMatKhau.Text.Trim();
                    }

                    nv.QuyenHan = (cboQuyenHan.Text.Trim() == "Quản lý");

                    context.NhanViens.Update(nv);
                    context.SaveChanges();
                    LichSuHelper.GhiLog("Cập nhật thông tin nhân viên: " + nv.HoTen);
                    MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            BatTatChucNang(false);
            LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null && dataGridView.CurrentRow.Cells[0].Value != null)
            {
                if (MessageBox.Show("Xác nhận xóa nhân viên này khỏi hệ thống?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // Dùng Cells[0] thay vì Cells["ID"] để fix lỗi văng app
                    id = Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value.ToString());
                    var nv = context.NhanViens.Find(id);

                    if (nv != null)
                    {
                        context.NhanViens.Remove(nv);
                        context.SaveChanges();
                        LichSuHelper.GhiLog("Xóa nhân viên có ID: " + nv.ID);
                        MessageBox.Show("Đã xóa dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LoadData();

            // Xóa trắng các ô nhập liệu khi hủy
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.SelectedIndex = -1;
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadData();
            }
            else
            {
                var danhSachLoc = context.NhanViens
                    .Where(nv => nv.HoTen.ToLower().Contains(tuKhoa) ||
                                 nv.TenDangNhap.ToLower().Contains(tuKhoa) ||
                                 nv.DienThoai.Contains(tuKhoa))
                    .ToList();

                dataGridView.DataSource = danhSachLoc;
            }
        }
    }
}