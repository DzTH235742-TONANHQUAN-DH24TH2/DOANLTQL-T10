using QuanLyCuaHangXeMayDien.Data;
using QuanLyCuaHangXeMayDien.Helpers;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangXeMayDien.Forms
{
    public partial class frmLoaiXe : Form
    {
        QLXMDDbContext context = new QLXMDDbContext();
        bool xuLyThem = false;
        int id;

        public frmLoaiXe()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenXe.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void frmLoaiXe_Load(object sender, EventArgs e)
        {
            // Gọi hàm làm đẹp DataGridView từ class UIHelper
            UIHelper.FormatDataGrid(dataGridView);

            // Tự động làm đẹp các nút bấm (Flat Design)
            BatTatChucNang(false);
            LoadData();
        }

        private void LoadData()
        {
            var lsp = context.LoaiXes.ToList();

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = lsp;

            txtTenXe.DataBindings.Clear();
            txtTenXe.DataBindings.Add("Text", bindingSource, "TenLoai", false, DataSourceUpdateMode.Never);

            dataGridView.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenXe.Clear();
            txtTenXe.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false;
            BatTatChucNang(true);

            if (dataGridView.CurrentRow != null && dataGridView.CurrentRow.Cells[0].Value != null)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value.ToString());
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenXe.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại xe!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                var lsp = new LoaiXe();
                lsp.TenLoai = txtTenXe.Text.Trim();
                context.LoaiXes.Add(lsp);
                context.SaveChanges();
                MessageBox.Show("Thêm loại xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                var lsp = context.LoaiXes.Find(id);
                if (lsp != null)
                {
                    lsp.TenLoai = txtTenXe.Text.Trim();
                    context.LoaiXes.Update(lsp);
                    context.SaveChanges();
                    MessageBox.Show("Cập nhật loại xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            BatTatChucNang(false);
            LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null && dataGridView.CurrentRow.Cells[0].Value != null)
            {
                if (MessageBox.Show("Xác nhận xóa loại xe này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    id = Convert.ToInt32(dataGridView.CurrentRow.Cells[0].Value.ToString());
                    var lsp = context.LoaiXes.Find(id);

                    if (lsp != null)
                    {
                        try
                        {
                            context.LoaiXes.Remove(lsp);
                            context.SaveChanges();

                            MessageBox.Show("Đã xóa dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();
                        }
                        catch (Exception)
                        {
                            MessageBox.Show("Không thể xóa loại xe này vì đang có dữ liệu liên kết (ví dụ: đang có xe thuộc loại này)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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