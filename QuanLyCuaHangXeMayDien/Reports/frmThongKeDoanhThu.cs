using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

// Nạp các class Model và DbContext của bạn
using QuanLyCuaHangXeMayDien.Data;

namespace QuanLyCuaHangXeMayDien.Reports
{
    public partial class frmThongKeDoanhThu : Form
    {
        // 1. Khai báo ReportViewer để tự tạo bằng code
        private ReportViewer reportViewer1;

        // 2. Khởi tạo DbContext và DataTable
        private QLXMDDbContext context = new QLXMDDbContext();
        private QLXMDDataSet.DanhSachHoaDonDataTable dataTable = new QLXMDDataSet.DanhSachHoaDonDataTable();

        public frmThongKeDoanhThu()
        {
            InitializeComponent();

            // Tự động tạo ReportViewer và gắn nó lấp đầy Form
            reportViewer1 = new ReportViewer();
            reportViewer1.Dock = DockStyle.Fill;
            this.Controls.Add(reportViewer1);

            // Cài đặt hiển thị cho Form
            this.Text = "Thống Kê Doanh Thu";

            // ĐÃ XÓA 2 DÒNG CenterScreen VÀ Maximized Ở ĐÂY ĐỂ ÉP NÓ THEO KÍCH THƯỚC CỦA PANEL MAIN

            // Gắn sự kiện khi Form load lên
            this.Load += FrmThongKeDoanhThu_Load;
        }

        private void FrmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy dữ liệu Hóa đơn từ Database và tính tổng tiền
                var danhSachHoaDon = context.HoaDons.Select(h => new
                {
                    ID = h.ID,
                    HoVaTenNhanVien = h.NhanVien != null ? h.NhanVien.HoTen : "Không rõ",
                    HoVaTenKhachHang = h.KhachHang != null ? h.KhachHang.HoTen : "Khách lẻ",
                    NgayLap = h.NgayLap,
                    // Tự động tính Tổng tiền bằng cách quét qua các Chi tiết hóa đơn
                    TongTienHoaDon = context.ChiTietHoaDons
                                            .Where(c => c.HoaDonID == h.ID)
                                            .Sum(c => (double?)(c.SoLuong * c.DonGia)) ?? 0
                }).ToList();

                // 2. Xóa sạch dữ liệu cũ và đổ dữ liệu mới vào DataTable
                dataTable.Clear();
                foreach (var hd in danhSachHoaDon)
                {
                    dataTable.Rows.Add(hd.ID, hd.HoVaTenNhanVien, hd.HoVaTenKhachHang, hd.NgayLap, hd.TongTienHoaDon);
                }

                // 3. Cấu hình ReportViewer
                ReportDataSource rds = new ReportDataSource();
                rds.Name = "DanhSachHoaDon";
                rds.Value = dataTable;

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(rds);

                // 4. Trỏ đường dẫn tới file thiết kế .rdlc của bạn
                string projectPath = Directory.GetParent(Application.StartupPath).Parent.Parent.Parent.FullName;
                reportViewer1.LocalReport.ReportPath = Path.Combine(projectPath, @"Reports\rptThongKeDoanhThu.rdlc");

                // 5. Cấu hình chế độ hiển thị trang in
                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;

                // Vẽ báo cáo ra màn hình
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}