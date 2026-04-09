using QuanLyCuaHangXeMayDien.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class frmTaiKhoan : Form
    {
        private QLXMDDbContext context = new QLXMDDbContext();
        private int nhanVienID;

        public frmTaiKhoan(int id)
        {
            InitializeComponent();
            this.nhanVienID = id;
            this.Load += FrmTaiKhoan_Load;
        }

        private void FrmTaiKhoan_Load(object sender, EventArgs e)
        {
            LoadDuLieu();
        }

        private void LoadDuLieu()
        {
            var nv = context.NhanViens.Find(nhanVienID);
            if (nv != null)
            {
                txtHoTen.Text = nv.HoTen;
                txtTenDangNhap.Text = nv.TenDangNhap;
                // Xóa trắng các ô mật khẩu
                txtMatKhauCu.Clear();
                txtMatKhauMoi.Clear();
                txtXacNhanMatKhau.Clear();
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra bỏ trống các ô bắt buộc
            if (string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                string.IsNullOrWhiteSpace(txtTenDangNhap.Text) ||
                string.IsNullOrWhiteSpace(txtMatKhauCu.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Họ tên, Tên đăng nhập và Mật khẩu cũ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nv = context.NhanViens.Find(nhanVienID);
            if (nv != null)
            {
                // 2. Kiểm tra mật khẩu cũ có đúng không
                if (txtMatKhauCu.Text.Trim() != nv.MatKhau)
                {
                    MessageBox.Show("Mật khẩu cũ không chính xác!", "Lỗi bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhauCu.Focus();
                    return;
                }

                // 3. Cập nhật thông tin cơ bản
                nv.HoTen = txtHoTen.Text.Trim();
                nv.TenDangNhap = txtTenDangNhap.Text.Trim();

                // 4. Xử lý đổi mật khẩu mới (nếu có nhập)
                if (!string.IsNullOrWhiteSpace(txtMatKhauMoi.Text))
                {
                    if (txtMatKhauMoi.Text != txtXacNhanMatKhau.Text)
                    {
                        MessageBox.Show("Mật khẩu mới và xác nhận không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    nv.MatKhau = txtMatKhauMoi.Text.Trim();
                }

                try
                {
                    context.SaveChanges();
                    MessageBox.Show("Cập nhật tài khoản thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}