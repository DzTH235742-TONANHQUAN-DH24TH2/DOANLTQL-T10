using QuanLyCuaHangXeMayDien.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class frmMain : Form
    {
        private Form activeForm = null;
        private QLXMDDbContext context = new QLXMDDbContext();
        private string hoVaTenNhanVien = "";

        public frmMain()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hệ Thống Quản Lý Cửa Hàng Xe Máy Điện";
            this.Load += FrmMain_Load;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();
        }

        private void DangNhap()
        {
        LamLai:
            frmDangNhap f = new frmDangNhap();

            if (f.ShowDialog() == DialogResult.OK)
            {
                string ten = f.txtTenDangNhap.Text;
                string mk = f.txtMatKhau.Text;

                var nv = context.NhanViens.SingleOrDefault(r => r.TenDangNhap == ten);

                if (nv == null)
                {
                    MessageBox.Show("Tên đăng nhập không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    goto LamLai;
                }

                if (mk == nv.MatKhau)
                {
                    hoVaTenNhanVien = nv.HoTen;

                    if (nv.QuyenHan == true)
                    {
                        QuyenQuanLy();
                    }
                    else
                    {
                        QuyenNhanVien();
                    }
                }
                else
                {
                    MessageBox.Show("Mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    goto LamLai;
                }
            }
            else
            {
                Application.Exit();
            }
        }

        public void ChuaDangNhap()
        {
            btnXeMayDien.Enabled = false; // Khóa nút Xe Máy Điện
            btnLoaiXe.Enabled = false;
            btnHangXe.Enabled = false;
            btnKhachHang.Enabled = false;
            btnNhanVien.Enabled = false;
            btnHoaDon.Enabled = false;
        }

        public void QuyenQuanLy()
        {
            btnXeMayDien.Enabled = true; // Quản lý được quyền mở Quản Lý Xe
            btnLoaiXe.Enabled = true;
            btnHangXe.Enabled = true;
            btnKhachHang.Enabled = true;
            btnNhanVien.Enabled = true;
            btnHoaDon.Enabled = true;
            this.Text = "Hệ Thống Quản Lý - Quản lý: " + hoVaTenNhanVien;
        }

        public void QuyenNhanVien()
        {
            btnXeMayDien.Enabled = false; // Nhân viên không được quyền nhập/xuất/xóa xe
            btnLoaiXe.Enabled = false;
            btnHangXe.Enabled = false;
            btnNhanVien.Enabled = false;
            btnKhachHang.Enabled = true;
            btnHoaDon.Enabled = true;
            this.Text = "Hệ Thống Quản Lý - Nhân viên: " + hoVaTenNhanVien;
        }

        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        // ================= CÁC NÚT MỞ FORM =================

        private void btnXeMayDien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmXeMayDien());
        }

        private void btnLoaiXe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmLoaiXe());
        }

        private void btnHangXe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHangXe());
        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmKhachHang());
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmNhanVien());
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHoaDon());
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new QuanLyCuaHangXeMayDien.Reports.frmThongKeDoanhThu());
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

    }
}