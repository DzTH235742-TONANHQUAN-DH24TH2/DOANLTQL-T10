using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using QuanLyCuaHangXeMayDien.Data;

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class frmXeMayDien : Form
    {
        private QLXMDDbContext context = new QLXMDDbContext();
        private int maXeDangChon = 0;

        public frmXeMayDien()
        {
            InitializeComponent();
            this.Load += FrmXeMayDien_Load;
            // Gắn sự kiện click vào bảng
            dgvXe.CellClick += DgvXe_CellClick;
        }

        private void FrmXeMayDien_Load(object sender, EventArgs e)
        {
            LoadComboBox();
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

        private void LoadData()
        {
            dgvXe.AutoGenerateColumns = false;

            var listXe = context.XeMayDiens.Select(x => new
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
                maXeDangChon = Convert.ToInt32(row.Cells["ID"].Value);

                txtTenXe.Text = row.Cells["TenXe"].Value?.ToString();
                txtDonGia.Text = row.Cells["DonGia"].Value?.ToString();
                txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString();

                cmbNhaSanXuat.Text = row.Cells["NhaSanXuat"].Value?.ToString();
                cmbLoaiXe.Text = row.Cells["LoaiXe"].Value?.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var xeMoi = new XeMayDien
                {
                    TenXe = txtTenXe.Text,
                    DonGia = int.Parse(txtDonGia.Text),
                    SoLuong = int.Parse(txtSoLuong.Text),
                    NhaSanXuatID = (int)cmbNhaSanXuat.SelectedValue,
                    LoaiXeID = (int)cmbLoaiXe.SelectedValue
                };

                context.XeMayDiens.Add(xeMoi);
                context.SaveChanges();
                MessageBox.Show("Thêm thành công!", "Thông báo");
                LoadData();
                btnLamMoi_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm. Vui lòng kiểm tra lại số liệu nhập vào!", "Lỗi");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (maXeDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn xe cần sửa từ danh sách!", "Thông báo");
                return;
            }

            try
            {
                var xeSua = context.XeMayDiens.Find(maXeDangChon);
                if (xeSua != null)
                {
                    xeSua.TenXe = txtTenXe.Text;
                    xeSua.DonGia = int.Parse(txtDonGia.Text);
                    xeSua.SoLuong = int.Parse(txtSoLuong.Text);
                    xeSua.NhaSanXuatID = (int)cmbNhaSanXuat.SelectedValue;
                    xeSua.LoaiXeID = (int)cmbLoaiXe.SelectedValue;

                    context.SaveChanges();
                    MessageBox.Show("Sửa thành công!", "Thông báo");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa. Vui lòng kiểm tra lại số liệu!", "Lỗi");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (maXeDangChon == 0)
            {
                MessageBox.Show("Vui lòng chọn xe cần xóa từ danh sách!", "Thông báo");
                return;
            }

            try
            {
                var xeXoa = context.XeMayDiens.Find(maXeDangChon);
                if (xeXoa != null)
                {
                    if (MessageBox.Show("Bạn có chắc chắn muốn xóa mẫu xe này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        context.XeMayDiens.Remove(xeXoa);
                        context.SaveChanges();
                        MessageBox.Show("Xóa thành công!", "Thông báo");
                        LoadData();
                        btnLamMoi_Click(sender, e);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa xe này vì dữ liệu đang liên kết với Hóa Đơn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTenXe.Clear();
            txtDonGia.Clear();
            txtSoLuong.Clear();
            maXeDangChon = 0;
            txtTenXe.Focus();
        }
    }
}