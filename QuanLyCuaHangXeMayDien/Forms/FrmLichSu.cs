using System;
using System.Linq;
using System.Windows.Forms;
using QuanLyCuaHangXeMayDien.Data;
using QuanLyCuaHangXeMayDien.Helpers;

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class FrmLichSu : Form
    {
        QLXMDDbContext context = new QLXMDDbContext();

        public FrmLichSu()
        {
            InitializeComponent();
            this.Load += FrmLichSu_Load;
        }

        private void FrmLichSu_Load(object sender, EventArgs e)
        {
            UIHelper.FormatDataGrid(dataGridView1);
            dataGridView1.AutoGenerateColumns = false;
            LoadDanhSach();
        }

        // Hàm tải danh sách (có hỗ trợ tìm kiếm nếu truyền từ khóa vào)
        private void LoadDanhSach(string tuKhoa = "")
        {
            var query = context.LichSus.AsQueryable();

            // Nếu có gõ từ khóa tìm kiếm
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                tuKhoa = tuKhoa.ToLower();
                query = query.Where(x => x.NhanVien.HoTen.ToLower().Contains(tuKhoa) ||
                                         x.HanhDong.ToLower().Contains(tuKhoa));
            }

            var data = query
                .OrderByDescending(x => x.ThoiGian)
                .Select(x => new
                {
                    ThoiGian = x.ThoiGian.ToString("dd/MM/yyyy HH:mm:ss"),
                    NhanVien = x.NhanVien.HoTen,
                    QuyenHan = x.NhanVien.QuyenHan ? "Quản trị viên" : "Nhân viên",
                    HanhDong = x.HanhDong
                }).ToList();

            dataGridView1.DataSource = data;
        }

        // Sự kiện click nút Tìm Kiếm
        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadDanhSach(txtTimKiem.Text.Trim());
        }

        // Sự kiện click nút Xóa (Xóa toàn bộ lịch sử)
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa TOÀN BỘ lịch sử hoạt động không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var allLogs = context.LichSus.ToList();
                context.LichSus.RemoveRange(allLogs);
                context.SaveChanges();

                LoadDanhSach(); // Tải lại bảng cho trống
                MessageBox.Show("Đã xóa toàn bộ lịch sử!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}