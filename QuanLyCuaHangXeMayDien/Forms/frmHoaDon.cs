using QuanLyCuaHangXeMayDien.Data;
using QuanLyCuaHangXeMayDien.Helpers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class frmHoaDon : Form
    {
        // Khởi tạo kết nối database
        QLXMDDbContext context = new QLXMDDbContext();
        int idDangChon = 0;

        public frmHoaDon()
        {
            InitializeComponent();

            // Gắn sự kiện Load và các sự kiện chọn dòng trên bảng
            this.Load += frmHoaDon_Load;
            dataGridView.CellClick += DataGridView_CellClick;
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            // Làm đẹp bảng DataGridView bằng UIHelper đã tạo
            UIHelper.FormatDataGrid(dataGridView);
            dataGridView.AutoGenerateColumns = false;

            // Tải dữ liệu lên bảng
            LoadData();
        }

        /// <summary>
        /// Hàm tải dữ liệu: Kết hợp logic Class DanhSachHoaDon và lệnh Sum tính tiền từ code cũ
        /// </summary>
        private void LoadData(string tuKhoa = "")
        {
            try
            {
                var query = context.HoaDons.AsQueryable();

                // Lọc tìm kiếm nếu có từ khóa (theo tên khách hoặc tên nhân viên)
                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    query = query.Where(r => r.KhachHang.HoTen.ToLower().Contains(tuKhoa) ||
                                              r.NhanVien.HoTen.ToLower().Contains(tuKhoa));
                }

                // Dùng class DanhSachHoaDon để chứa dữ liệu hiển thị (giống code cũ của bạn)
                List<DanhSachHoaDon> hdList = query.Select(r => new DanhSachHoaDon
                {
                    ID = r.ID,
                    NhanVienID = r.NhanVienID,
                    HoVaTenNhanVien = r.NhanVien.HoTen,
                    KhachHangID = r.KhachHangID,
                    HoVaTenKhachHang = r.KhachHang.HoTen,
                    NgayLap = r.NgayLap,
                    // Tuyệt chiêu tính tổng tiền từ bảng Chi Tiết Hóa Đơn
                    TongTienHoaDon = context.ChiTietHoaDons
                                            .Where(ct => ct.HoaDonID == r.ID)
                                            .Sum(ct => (double?)(ct.SoLuong * ct.DonGia)) ?? 0,
                    XemChiTiet = "Xem chi tiết"
                }).ToList();

                dataGridView.DataSource = hdList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách hóa đơn: " + ex.Message);
            }
        }

        private void DataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Lấy ID hóa đơn khi người dùng click vào một dòng
                if (dataGridView.Rows[e.RowIndex].Cells["ID"].Value != null)
                {
                    idDangChon = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value);
                }
            }
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            // Mở form Chi Tiết để tạo mới (giống logic code cũ của bạn)
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                chiTiet.ShowDialog();
                LoadData(); // Nạp lại bảng sau khi đóng form chi tiết
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần xóa từ danh sách!", "Thông báo");
                return;
            }

            if (MessageBox.Show("Xác nhận xóa hóa đơn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var hd = context.HoaDons.Find(idDangChon);
                    if (hd != null)
                    {
                        // Xóa các chi tiết trong hóa đơn trước để tránh lỗi khóa ngoại
                        var chiTietList = context.ChiTietHoaDons.Where(ct => ct.HoaDonID == idDangChon).ToList();
                        context.ChiTietHoaDons.RemoveRange(chiTietList);

                        // Xóa hóa đơn chính
                        context.HoaDons.Remove(hd);
                        context.SaveChanges();

                        idDangChon = 0;
                        LoadData();
                        MessageBox.Show("Đã xóa hóa đơn thành công!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            // Tìm kiếm dựa trên ô txtTimKiem
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            LoadData(tuKhoa);
        }
    }
}