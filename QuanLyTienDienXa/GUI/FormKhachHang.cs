using QuanLyTienDienXa.BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTienDienXa.GUI
{
    public partial class FormKhachHang : Form
    {
        KhachHangBUS bus = new KhachHangBUS();
        public FormKhachHang()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void FormKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            dgvKhachHang.DataSource = bus.GetAll();
        }

       
        private void btnTimKiem_Click_1(object sender, EventArgs e)
        {
            dgvKhachHang.DataSource = bus.Search(txtTimKiem.Text);

        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            try
            {
                bus.Insert(
                    txtMaKH.Text,
                    txtTenChuHo.Text,
                    txtDiaChi.Text,
                    txtSDT.Text
                );

                MessageBox.Show("Thêm thành công");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            try
            {
                bus.Update(
                    txtMaKH.Text,
                    txtTenChuHo.Text,
                    txtDiaChi.Text,
                    txtSDT.Text
                );

                MessageBox.Show("Sửa thành công");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }

        private void btnLamMoi_Click_1(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnNgungSuDung_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ngừng khách hàng?", "Xác nhận",
                            MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bus.Delete(txtMaKH.Text);
                LoadData();
            }


        }

        private void dgvKhachHang_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            if (i >= 0)
            {
                txtMaKH.Text = dgvKhachHang.Rows[i].Cells["MaKH"].Value.ToString();
                txtTenChuHo.Text = dgvKhachHang.Rows[i].Cells["TenChuHo"].Value.ToString();
                txtDiaChi.Text = dgvKhachHang.Rows[i].Cells["DiaChi"].Value.ToString();
                txtSDT.Text = dgvKhachHang.Rows[i].Cells["SDT"].Value.ToString();
            }

        }
    }
}
