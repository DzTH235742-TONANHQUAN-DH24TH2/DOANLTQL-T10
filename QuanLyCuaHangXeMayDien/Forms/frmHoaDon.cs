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
        QLXMDDbContext context = new QLXMDDbContext();
        int idDangChon = 0;

        public frmHoaDon()
        {
            InitializeComponent();
            this.Load += frmHoaDon_Load;
            dataGridView.CellClick += DataGridView_CellClick;
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            UIHelper.FormatDataGrid(dataGridView);
            dataGridView.AutoGenerateColumns = false;

            // --- THÊM DẤU CHẤM CHO CỘT TỔNG TIỀN ---
            if (dataGridView.Columns["TongTienHoaDon"] != null)
            {
                dataGridView.Columns["TongTienHoaDon"].DefaultCellStyle.Format = "N0";
                dataGridView.Columns["TongTienHoaDon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            LoadData();
        }

        private void LoadData(string tuKhoa = "")
        {
            try
            {
                var query = context.HoaDons.AsQueryable();

                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    query = query.Where(r => r.KhachHang.HoTen.ToLower().Contains(tuKhoa) ||
                                              r.NhanVien.HoTen.ToLower().Contains(tuKhoa));
                }

                List<DanhSachHoaDon> hdList = query.Select(r => new DanhSachHoaDon
                {
                    ID = r.ID,
                    NhanVienID = r.NhanVienID,
                    HoVaTenNhanVien = r.NhanVien.HoTen,
                    KhachHangID = r.KhachHangID,
                    HoVaTenKhachHang = r.KhachHang.HoTen,
                    NgayLap = r.NgayLap,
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
                if (dataGridView.Rows[e.RowIndex].Cells["ID"].Value != null)
                {
                    idDangChon = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value);
                }
            }
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                chiTiet.ShowDialog();
                LoadData();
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
                        var chiTietList = context.ChiTietHoaDons.Where(ct => ct.HoaDonID == idDangChon).ToList();
                        context.ChiTietHoaDons.RemoveRange(chiTietList);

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
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            LoadData(tuKhoa);
        }
    }
}