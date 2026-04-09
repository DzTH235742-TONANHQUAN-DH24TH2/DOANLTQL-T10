using QuanLyCuaHangXeMayDien.Data;
using QuanLyCuaHangXeMayDien.Helpers;
using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class frmHoaDon_ChiTiet : Form
    {
        QLXMDDbContext context = new QLXMDDbContext();
        int id;
        BindingList<DanhSachHoaDon_ChiTiet> hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>();

        public frmHoaDon_ChiTiet()
        {
            InitializeComponent();
        }

        public frmHoaDon_ChiTiet(int maHoaDon)
        {
            InitializeComponent();
            id = maHoaDon;
        }

        private void frmHoaDon_ChiTiet_Load(object sender, EventArgs e)
        {
            UIHelper.FormatDataGrid(dataGridView);
            numDonGiaBan.Maximum = 2000000000;

            // --- BẬT DẤU CHẤM PHÂN CÁCH HÀNG NGHÌN Ô NHẬP ---
            numDonGiaBan.ThousandsSeparator = true;
            numSoLuongBan.ThousandsSeparator = true;

            // --- ĐỊNH DẠNG DẤU CHẤM CHO CỘT TIỀN ---
            if (dataGridView.Columns["DonGiaBan"] != null)
            {
                dataGridView.Columns["DonGiaBan"].DefaultCellStyle.Format = "N0";
                dataGridView.Columns["DonGiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (dataGridView.Columns["ThanhTien"] != null)
            {
                dataGridView.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
                dataGridView.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            cboNhanVien.DataSource = context.NhanViens.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "HoTen";

            LoadComboboxKhachHang();

            cboXe.DataSource = context.XeMayDiens.ToList();
            cboXe.ValueMember = "ID";
            cboXe.DisplayMember = "TenXe";

            cboXe.SelectedIndexChanged += cboXe_SelectedIndexChanged;

            dataGridView.AutoGenerateColumns = false;

            if (id != 0)
            {
                var hd = context.HoaDons.Find(id);
                if (hd != null)
                {
                    cboNhanVien.SelectedValue = hd.NhanVienID;
                    cboKhachHang.SelectedValue = hd.KhachHangID;
                }

                var ct = context.ChiTietHoaDons.Where(r => r.HoaDonID == id).Select(r => new DanhSachHoaDon_ChiTiet
                {
                    ID = r.ID,
                    XeMayDienID = r.XeMayDienID,
                    TenXe = r.XeMayDien.TenXe,
                    SoLuongBan = (short)r.SoLuong,
                    DonGiaBan = r.DonGia,
                    ThanhTien = r.SoLuong * r.DonGia
                }).ToList();

                hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>(ct);
            }
            dataGridView.DataSource = hoaDonChiTiet;

            cboXe_SelectedIndexChanged(sender, e);
        }

        private void LoadComboboxKhachHang()
        {
            context = new QLXMDDbContext();
            cboKhachHang.DataSource = context.KhachHangs.ToList();
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.DisplayMember = "HoTen";
        }

        private void btnThemKhachHang_Click(object sender, EventArgs e)
        {
            frmKhachHang f = new frmKhachHang();
            f.StartPosition = FormStartPosition.CenterParent;
            f.ShowDialog();
            LoadComboboxKhachHang();
        }

        private void cboXe_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboXe.SelectedValue != null && int.TryParse(cboXe.SelectedValue.ToString(), out int maXe))
            {
                var xe = context.XeMayDiens.Find(maXe);
                if (xe != null)
                {
                    numDonGiaBan.Value = (decimal)xe.DonGia;
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboXe.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn xe để thêm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maXe = Convert.ToInt32(cboXe.SelectedValue);
            var existing = hoaDonChiTiet.FirstOrDefault(x => x.XeMayDienID == maXe);

            if (existing != null)
            {
                existing.SoLuongBan = (short)numSoLuongBan.Value;
                existing.DonGiaBan = (int)numDonGiaBan.Value;
                existing.ThanhTien = (int)(numSoLuongBan.Value * numDonGiaBan.Value);
                dataGridView.Refresh();
            }
            else
            {
                hoaDonChiTiet.Add(new DanhSachHoaDon_ChiTiet
                {
                    XeMayDienID = maXe,
                    TenXe = cboXe.Text,
                    SoLuongBan = (short)numSoLuongBan.Value,
                    DonGiaBan = (int)numDonGiaBan.Value,
                    ThanhTien = (int)(numSoLuongBan.Value * numDonGiaBan.Value)
                });
            }
            numSoLuongBan.Value = 1;
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                int rowIndex = dataGridView.CurrentRow.Index;
                hoaDonChiTiet.RemoveAt(rowIndex);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một xe trong danh sách bên dưới để xóa bỏ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (hoaDonChiTiet.Count == 0)
            {
                MessageBox.Show("Chưa có xe nào trong hóa đơn! Vui lòng Thêm xe trước.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            HoaDon hd = (id == 0) ? new HoaDon { NgayLap = DateTime.Now } : context.HoaDons.Find(id);
            hd.NhanVienID = (int)cboNhanVien.SelectedValue;
            hd.KhachHangID = (int)cboKhachHang.SelectedValue;

            if (id == 0)
            {
                context.HoaDons.Add(hd);
            }
            else
            {
                var oldCt = context.ChiTietHoaDons.Where(x => x.HoaDonID == id);
                context.ChiTietHoaDons.RemoveRange(oldCt);
            }

            context.SaveChanges();

            foreach (var item in hoaDonChiTiet)
            {
                context.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    HoaDonID = hd.ID,
                    XeMayDienID = item.XeMayDienID,
                    SoLuong = item.SoLuongBan,
                    DonGia = item.DonGiaBan
                });
            }

            context.SaveChanges();
            LichSuHelper.GhiLog("Lập hóa đơn bán hàng thành công (Mã HĐ: " + hd.ID + ")");
            MessageBox.Show("Đã xác nhận và tạo hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            if (hoaDonChiTiet.Count > 0)
            {
                if (MessageBox.Show("Bạn có danh sách xe chưa xác nhận. Hủy bỏ hóa đơn này?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    this.Close();
                }
            }
            else
            {
                this.Close();
            }
        }
    }
}