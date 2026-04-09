using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();

            // Gắn sự kiện nhấn phím cho 2 ô nhập liệu ngay khi khởi động Form
            txtTenDangNhap.KeyDown += txtTenDangNhap_KeyDown;
            txtMatKhau.KeyDown += txtMatKhau_KeyDown;
        }

        // Khi nhấn nút Đăng nhập
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        // Khi nhấn nút Hủy bỏ
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        // Nhấn Enter ở ô Tên đăng nhập -> Nhảy xuống ô Mật khẩu
        private void txtTenDangNhap_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Tắt tiếng "Bíp" khó chịu của Windows
                txtMatKhau.Focus();        // Nhảy con trỏ nhấp nháy xuống ô Mật khẩu
            }
        }

        // Nhấn Enter ở ô Mật khẩu -> Đăng nhập luôn
        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;  // Tắt tiếng "Bíp"
                btnDangNhap.PerformClick(); // Lệnh này tương đương với việc lấy chuột click vào nút Đăng nhập
            }
        }
    }
}