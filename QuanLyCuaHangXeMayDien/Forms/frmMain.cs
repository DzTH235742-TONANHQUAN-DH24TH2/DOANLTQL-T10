using QuanLyCuaHangXeMayDien.Data;
using System;
using System.Linq;
using System.Windows.Forms;
// Nếu thư mục chứa QLXMDDbContext khác, hãy thêm using vào đây (ví dụ: using QuanLyCuaHangXeMayDien.Data;)

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class frmMain : Form
    {
        private Form activeForm = null;

        // Khởi tạo DbContext (bạn kiểm tra lại tên QLXMDDbContext và NhanViens cho khớp với file của bạn nhé)
        private QLXMDDbContext context = new QLXMDDbContext();
        private string hoVaTenNhanVien = "";

        public frmMain()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Hệ Thống Quản Lý Cửa Hàng Xe Máy Điện";

            // Gắn sự kiện Load để tự động bật form đăng nhập khi mở app
            this.Load += FrmMain_Load;
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap(); // Khóa các nút lại
            DangNhap();     // Bật hộp thoại đăng nhập
        }

        // ================= PHẦN XỬ LÝ ĐĂNG NHẬP & PHÂN QUYỀN =================
        private void DangNhap()
        {
        LamLai:
            frmDangNhap f = new frmDangNhap();

            if (f.ShowDialog() == DialogResult.OK)
            {
                string ten = f.txtTenDangNhap.Text;
                string mk = f.txtMatKhau.Text;

                // Tìm nhân viên trong CSDL (sửa 'NhanViens' thành tên bảng của bạn nếu bị gạch đỏ)
                var nv = context.NhanViens.SingleOrDefault(r => r.TenDangNhap == ten);

                if (nv == null)
                {
                    MessageBox.Show("Tên đăng nhập không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    goto LamLai;
                }

                // Kiểm tra mật khẩu mã hóa bằng BCrypt
                if (mk == nv.MatKhau)
                {
                    hoVaTenNhanVien = nv.HoTen;

                    // Phân quyền (Giả sử QuyenHan kiểu bool: true = Quản lý, false = Nhân viên)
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
                // Bấm hủy hoặc dấu X thì tắt luôn chương trình
                Application.Exit();
            }
        }

        public void ChuaDangNhap()
        {
            // Khóa tất cả các nút chức năng
            btnLoaiXe.Enabled = false;
            btnHangXe.Enabled = false;
            btnKhachHang.Enabled = false;
            btnNhanVien.Enabled = false;
            btnHoaDon.Enabled = false;
        }

        public void QuyenQuanLy()
        {
            // Quản lý được mở hết tất cả các nút
            btnLoaiXe.Enabled = true;
            btnHangXe.Enabled = true;
            btnKhachHang.Enabled = true;
            btnNhanVien.Enabled = true;
            btnHoaDon.Enabled = true;

            // Hiển thị tên người đang trực lên tiêu đề Form
            this.Text = "Hệ Thống Quản Lý - Quản lý: " + hoVaTenNhanVien;
        }

        public void QuyenNhanVien()
        {
            // Nhân viên bị khóa nút quản lý xe, hãng xe, nhân viên
            btnLoaiXe.Enabled = false;
            btnHangXe.Enabled = false;
            btnNhanVien.Enabled = false;

            // Chỉ cho phép thao tác Khách hàng và Hóa đơn
            btnKhachHang.Enabled = true;
            btnHoaDon.Enabled = true;

            // Hiển thị tên người đang trực lên tiêu đề Form
            this.Text = "Hệ Thống Quản Lý - Nhân viên: " + hoVaTenNhanVien;
        }

        // ================= PHẦN MỞ FORM CON CỦA BẠN =================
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
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}