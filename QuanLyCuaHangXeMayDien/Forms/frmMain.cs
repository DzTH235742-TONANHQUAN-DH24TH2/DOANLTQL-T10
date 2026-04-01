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

                if (nv.MatKhau != mk)
                {
                    MessageBox.Show("Mật khẩu không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    goto LamLai;
                }

                hoVaTenNhanVien = nv.HoTen;
                DaDangNhap();
            }
            else
            {
                Application.Exit();
            }
        }

        private void ChuaDangNhap()
        {
            panel1.Enabled = false;
            label1.Text = "Chưa đăng nhập";
        }

        private void DaDangNhap()
        {
            panel1.Enabled = true;
            label1.Text = "Xin chào: " + hoVaTenNhanVien;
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

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}