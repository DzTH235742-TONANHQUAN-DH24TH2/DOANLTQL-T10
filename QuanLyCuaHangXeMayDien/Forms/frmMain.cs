using QuanLyCuaHangXeMayDien.Data;
using QuanLyCuaHangXeMayDien.Helpers;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class frmMain : Form
    {
        private Form activeForm = null;
        private QLXMDDbContext context = new QLXMDDbContext();
        private int loggedInNhanVienID = 0; // Lưu ID nhân viên đang đăng nhập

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

                if (nv == null || nv.MatKhau != mk)
                {
                    MessageBox.Show("Thông tin đăng nhập không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    goto LamLai;
                }

                loggedInNhanVienID = nv.ID; // Lưu ID lại để dùng cho chức năng Tài Khoản
                DaDangNhap();

                LichSuHelper.CurrentNhanVienID = nv.ID; // Chốt ID người đang dùng máy
                LichSuHelper.GhiLog("Đăng nhập hệ thống");
            }
            else
            {
                Application.Exit();
            }
        }

        private void ChuaDangNhap()
        {
            panel1.Enabled = false;
            panelRight.Enabled = false;
            loggedInNhanVienID = 0;
        }

        private void DaDangNhap()
        {
            panel1.Enabled = true;
            panelRight.Enabled = true;
        }

        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        // ================= CÁC NÚT MENU TRÁI =================
        private void btnXeMayDien_Click(object sender, EventArgs e) => OpenChildForm(new frmXeMayDien());
        private void btnLoaiXe_Click(object sender, EventArgs e) => OpenChildForm(new frmLoaiXe());
        private void btnHangXe_Click(object sender, EventArgs e) => OpenChildForm(new frmHangXe());
        private void btnKhachHang_Click(object sender, EventArgs e) => OpenChildForm(new frmKhachHang());
        private void btnNhanVien_Click(object sender, EventArgs e) => OpenChildForm(new frmNhanVien());
        private void btnHoaDon_Click(object sender, EventArgs e) => OpenChildForm(new frmHoaDon());

        // ================= CÁC NÚT TIỆN ÍCH PHẢI =================

        // 1. Nút Xem Thông Tin (Mở Form Tài Khoản)
        private void btnXem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTaiKhoan(loggedInNhanVienID));
        }

        // 2. Nút Đăng Xuất (Về màn hình đăng nhập)
        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (activeForm != null) activeForm.Close();
                LichSuHelper.GhiLog("Đăng xuất hệ thống");
                ChuaDangNhap();
                DangNhap();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnLichSu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmLichSu());
        }
    }
}