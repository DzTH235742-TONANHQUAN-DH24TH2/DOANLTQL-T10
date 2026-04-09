using QuanLyCuaHangXeMayDien.Data;
using QuanLyCuaHangXeMayDien.Helpers;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class frmHangXe : Form
    {
        QLXMDDbContext context = new QLXMDDbContext();
        bool xuLyThem = false;
        int id;

        public frmHangXe()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenHangXe.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmHangXe_Load(object sender, EventArgs e)
        {
            // Chỉ làm đẹp DataGridView, không đổi màu nút bấm
            UIHelper.FormatDataGrid(dataGridView);

            BatTatChucNang(false);
            LoadData();
        }

        private void LoadData()
        {
            var nsx = context.NhaSanXuats.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = nsx;

            txtTenHangXe.DataBindings.Clear();
            txtTenHangXe.DataBindings.Add("Text", bindingSource, "TenNhaSanXuat", false, DataSourceUpdateMode.Never);

            dataGridView.AutoGenerateColumns = false;

            // Ép cột đầu tiên nhận ID để tránh lỗi DataPropertyName chưa được cấu hình ở Designer
            if (dataGridView.Columns.Count > 0)
            {
                dataGridView.Columns[0].DataPropertyName = "ID";
            }

            dataGridView.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenHangXe.Clear();
            txtTenHangXe.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);

            // Dùng Cells[0] thay vì Cells["ID"] để tránh lỗi sai tên cột ở Designer
            if (dataGridView.CurrentRow != null && dataGridView.CurrentRow.Cells[0].Value != null)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value.ToString());
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenHangXe.Text))
            {
                MessageBox.Show("Vui lòng nhập tên hãng xe!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (xuLyThem)
                {
                    var nsx = new NhaSanXuat();
                    nsx.TenNhaSanXuat = txtTenHangXe.Text.Trim();
                    context.NhaSanXuats.Add(nsx);
                    context.SaveChanges();
                    LichSuHelper.GhiLog("Thêm hãng xe mới: " + nsx.TenNhaSanXuat);
                    MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    var nsx = context.NhaSanXuats.Find(id);
                    if (nsx != null)
                    {
                        nsx.TenNhaSanXuat = txtTenHangXe.Text.Trim();
                        context.NhaSanXuats.Update(nsx);
                        context.SaveChanges();
                        LichSuHelper.GhiLog("Cập nhật hãng xe: " + nsx.TenNhaSanXuat);
                        MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                BatTatChucNang(false);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null && dataGridView.CurrentRow.Cells[0].Value != null)
            {
                if (MessageBox.Show("Xác nhận xóa hãng xe này?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value.ToString());
                    var nsx = context.NhaSanXuats.Find(id);

                    if (nsx != null)
                    {
                        try
                        {
                            context.NhaSanXuats.Remove(nsx);
                            context.SaveChanges();
                            LichSuHelper.GhiLog("Xóa hãng xe: " + nsx.TenNhaSanXuat);
                            MessageBox.Show("Đã xóa dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("Không thể xóa hãng xe này vì đang có dữ liệu liên kết!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LoadData();
        }

      
    }
}