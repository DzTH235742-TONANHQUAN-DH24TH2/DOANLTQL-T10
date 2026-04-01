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

            // Gắn sự kiện để đảm bảo Load và Click ăn khớp với code
            this.Load += frmXeMayDien_Load;
            dgvXe.CellClick += DgvXe_CellClick;
        }

        private void BatTatChucNang(bool giaTri)
        {
            // Bật/Tắt các nút
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri; // Chú ý: Nếu ngoài Design bạn đặt tên là btnHuyBo thì sửa chữ btnHuy lại nhé

            // Bật/Tắt các ô nhập liệu
            txtTenXe.Enabled = giaTri;
            txtDonGia.Enabled = giaTri;
            txtSoLuong.Enabled = giaTri;
            cmbNhaSanXuat.Enabled = giaTri;
            cmbLoaiXe.Enabled = giaTri;

            // Bật/Tắt các nút chức năng chính
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmXeMayDien_Load(object sender, EventArgs e)
        {
            // Chỉ làm đẹp DataGridView, KHÔNG đổi màu nút bấm theo yêu cầu
            UIHelper.FormatDataGrid(dgvXe);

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

            // Lọc tìm kiếm nếu có từ khóa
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
                    txtDonGia.Text = row.Cells["DonGia"].Value?.ToString();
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
                if (xuLyThem)
                {
                    var xeMoi = new XeMayDien
                    {
                        TenXe = txtTenXe.Text.Trim(),
                        DonGia = int.Parse(txtDonGia.Text.Trim()),
                        SoLuong = int.Parse(txtSoLuong.Text.Trim()),
                        NhaSanXuatID = (int)cmbNhaSanXuat.SelectedValue,
                        LoaiXeID = (int)cmbLoaiXe.SelectedValue
                    };

                    context.XeMayDiens.Add(xeMoi);
                    context.SaveChanges();
                    MessageBox.Show("Thêm xe mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var xeSua = context.XeMayDiens.Find(id);
                    if (xeSua != null)
                    {
                        xeSua.TenXe = txtTenXe.Text.Trim();
                        xeSua.DonGia = int.Parse(txtDonGia.Text.Trim());
                        xeSua.SoLuong = int.Parse(txtSoLuong.Text.Trim());
                        xeSua.NhaSanXuatID = (int)cmbNhaSanXuat.SelectedValue;
                        xeSua.LoaiXeID = (int)cmbLoaiXe.SelectedValue;

                        context.SaveChanges();
                        MessageBox.Show("Cập nhật thông tin xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                BatTatChucNang(false);
                LoadData();
            }
            catch (FormatException)
            {
                MessageBox.Show("Đơn giá và Số lượng phải là số nguyên!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                        MessageBox.Show("Đã xóa xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        id = 0; // Reset lại ID sau khi xóa

                        // Xóa trắng các ô nhập liệu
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
            // Chú ý: Nếu ô tìm kiếm ngoài Design bạn đặt tên khác thì đổi chữ txtTimKiem lại nhé
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            LoadData(tuKhoa);
        }
    }
}