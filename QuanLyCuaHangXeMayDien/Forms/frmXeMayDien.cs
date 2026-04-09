using QuanLyCuaHangXeMayDien.Data;
using QuanLyCuaHangXeMayDien.Helpers;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class frmXeMayDien : Form
    {
        private QLXMDDbContext context = new QLXMDDbContext();
        private bool xuLyThem = false;
        private int id = 0;

        public frmXeMayDien()
        {
            InitializeComponent();
            this.Load += frmXeMayDien_Load;
            dgvXe.CellClick += DgvXe_CellClick;
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenXe.Enabled = giaTri;
            txtDonGia.Enabled = giaTri;
            txtSoLuong.Enabled = giaTri;
            cmbNhaSanXuat.Enabled = giaTri;
            cmbLoaiXe.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmXeMayDien_Load(object sender, EventArgs e)
        {
            UIHelper.FormatDataGrid(dgvXe);

            // --- THÊM DẤU CHẤM CHO CỘT ĐƠN GIÁ ---
            if (dgvXe.Columns["DonGia"] != null)
            {
                dgvXe.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvXe.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            LoadComboBox();
            BatTatChucNang(false);
            LoadData();
        }

        private void LoadComboBox()
        {
            cmbNhaSanXuat.DataSource = context.NhaSanXuats.ToList();
            cmbNhaSanXuat.DisplayMember = "TenNhaSanXuat";
            cmbNhaSanXuat.ValueMember = "ID";

            cmbLoaiXe.DataSource = context.LoaiXes.ToList();
            cmbLoaiXe.DisplayMember = "TenLoai";
            cmbLoaiXe.ValueMember = "ID";
        }

        private void LoadData(string tuKhoa = "")
        {
            dgvXe.AutoGenerateColumns = false;
            var query = context.XeMayDiens.AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
            {
                query = query.Where(x => x.TenXe.ToLower().Contains(tuKhoa) ||
                                         x.NhaSanXuat.TenNhaSanXuat.ToLower().Contains(tuKhoa) ||
                                         x.LoaiXe.TenLoai.ToLower().Contains(tuKhoa));
            }

            var listXe = query.Select(x => new
            {
                ID = x.ID,
                TenXe = x.TenXe,
                DonGia = x.DonGia,
                SoLuong = x.SoLuong,
                NhaSanXuat = x.NhaSanXuat.TenNhaSanXuat,
                LoaiXe = x.LoaiXe.TenLoai
            }).ToList();

            dgvXe.DataSource = listXe;
        }

        private void DgvXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvXe.Rows[e.RowIndex];
                if (row.Cells["ID"].Value != null)
                {
                    id = Convert.ToInt32(row.Cells["ID"].Value);

                    txtTenXe.Text = row.Cells["TenXe"].Value?.ToString();

                    // Format có dấu chấm khi nạp lên ô TextBox
                    if (row.Cells["DonGia"].Value != null)
                        txtDonGia.Text = string.Format("{0:N0}", row.Cells["DonGia"].Value);

                    txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString();

                    cmbNhaSanXuat.Text = row.Cells["NhaSanXuat"].Value?.ToString();
                    cmbLoaiXe.Text = row.Cells["LoaiXe"].Value?.ToString();
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtTenXe.Clear();
            txtDonGia.Clear();
            txtSoLuong.Clear();
            cmbNhaSanXuat.SelectedIndex = -1;
            cmbLoaiXe.SelectedIndex = -1;

            txtTenXe.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                MessageBox.Show("Vui lòng chọn xe cần sửa từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            xuLyThem = false;
            BatTatChucNang(true);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenXe.Text) ||
                string.IsNullOrWhiteSpace(txtDonGia.Text) ||
                string.IsNullOrWhiteSpace(txtSoLuong.Text) ||
                cmbNhaSanXuat.SelectedValue == null ||
                cmbLoaiXe.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Loại bỏ tất cả dấu chấm (hoặc phẩy) người dùng vô tình gõ trước khi ép kiểu
                string giaTienSuaLoi = txtDonGia.Text.Replace(".", "").Replace(",", "").Trim();
                int donGiaChuan = int.Parse(giaTienSuaLoi);

                if (xuLyThem)
                {
                    var xeMoi = new XeMayDien
                    {
                        TenXe = txtTenXe.Text.Trim(),
                        DonGia = donGiaChuan,
                        SoLuong = int.Parse(txtSoLuong.Text.Trim()),
                        NhaSanXuatID = (int)cmbNhaSanXuat.SelectedValue,
                        LoaiXeID = (int)cmbLoaiXe.SelectedValue
                    };

                    context.XeMayDiens.Add(xeMoi);
                    context.SaveChanges();
                    LichSuHelper.GhiLog("Thêm xe máy mới: " + txtTenXe.Text.Trim());
                    MessageBox.Show("Thêm xe mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var xeSua = context.XeMayDiens.Find(id);
                    if (xeSua != null)
                    {
                        xeSua.TenXe = txtTenXe.Text.Trim();
                        xeSua.DonGia = donGiaChuan;
                        xeSua.SoLuong = int.Parse(txtSoLuong.Text.Trim());
                        xeSua.NhaSanXuatID = (int)cmbNhaSanXuat.SelectedValue;
                        xeSua.LoaiXeID = (int)cmbLoaiXe.SelectedValue;

                        context.SaveChanges();
                        LichSuHelper.GhiLog("Cập nhật thông tin xe máy: " + txtTenXe.Text.Trim());
                        MessageBox.Show("Cập nhật thông tin xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                BatTatChucNang(false);
                LoadData();
            }
            catch (FormatException)
            {
                MessageBox.Show("Đơn giá và Số lượng phải là số hợp lệ!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (id == 0)
            {
                MessageBox.Show("Vui lòng chọn xe cần xóa từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Xác nhận xóa mẫu xe này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var xeXoa = context.XeMayDiens.Find(id);
                    if (xeXoa != null)
                    {
                        context.XeMayDiens.Remove(xeXoa);
                        context.SaveChanges();
                        LichSuHelper.GhiLog("Xóa dữ liệu có ID: " + id);
                        MessageBox.Show("Đã xóa xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        id = 0;

                        txtTenXe.Clear();
                        txtDonGia.Clear();
                        txtSoLuong.Clear();
                        cmbNhaSanXuat.SelectedIndex = -1;
                        cmbLoaiXe.SelectedIndex = -1;

                        LoadData();
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Không thể xóa xe này vì dữ liệu đang liên kết với Hóa Đơn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LoadData();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            LoadData(tuKhoa);
        }
    }
}