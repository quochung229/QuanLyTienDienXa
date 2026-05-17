using QuanLyTienDienXa.BUS;
using QuanLyTienDienXa.DAL;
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
    public partial class FormCongTo : Form
    {
        CongToBUS bus = new CongToBUS();
        public FormCongTo()
        {
            InitializeComponent();
        }

        private void FormCongTo_Load(object sender, EventArgs e)
        {

            LoadData();
            LoadComboHopDong();
            LoadTinhTrang();

        }
        private void LoadData()
        {
            dgvCongTo.DataSource = bus.GetAll();

        }
        private void LoadComboHopDong()
            {
                string sql = @"
            SELECT MaHD 
            FROM HopDongDien
            WHERE TrangThai = 'DANG_HIEU_LUC'";

                cbHopDong.DataSource = DatabaseHelper.ExecuteQuery(sql);
                cbHopDong.DisplayMember = "MaHD";
                cbHopDong.ValueMember = "MaHD";
        }
        private void LoadTinhTrang()
        {
            cbTinhTrang.Items.Clear();

            cbTinhTrang.Items.Add("DANG_SU_DUNG");
            cbTinhTrang.Items.Add("TAM_NGUNG");
            cbTinhTrang.Items.Add("DA_THAY");
            cbTinhTrang.Items.Add("HONG");

            cbTinhTrang.SelectedIndex = 0;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                bus.Insert(
                    txtMaCT.Text,
                    cbHopDong.SelectedValue.ToString(),
                    txtLoaiCT.Text,
                    dtNgayLap.Value,
                    int.Parse(txtChiSoBanDau.Text),
                    cbTinhTrang.Text,
                    txtSerial.Text
                );

                MessageBox.Show("Thêm thành công");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            bus.Update(
                    txtMaCT.Text,
                    txtLoaiCT.Text,
                    dtNgayLap.Value,
                    int.Parse(txtChiSoBanDau.Text),
                    cbTinhTrang.Text,
                    txtSerial.Text
                );

            MessageBox.Show("Cập nhật thành công");
            LoadData();


        }

        private void btnNgung_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Ngừng công tơ?", "Xác nhận",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                bus.Delete(txtMaCT.Text);
                LoadData();
            }

        }

        private void dgvCongTo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;

            if (i >= 0)
            {
                txtMaCT.Text = dgvCongTo.Rows[i].Cells["MaCT"].Value.ToString();
                cbHopDong.SelectedValue = dgvCongTo.Rows[i].Cells["MaHD"].Value.ToString();
                txtLoaiCT.Text = dgvCongTo.Rows[i].Cells["LoaiCT"].Value.ToString();
                dtNgayLap.Value = Convert.ToDateTime(dgvCongTo.Rows[i].Cells["NgayLapDat"].Value);
                txtChiSoBanDau.Text = dgvCongTo.Rows[i].Cells["ChiSoBanDau"].Value.ToString();
                cbTinhTrang.Text = dgvCongTo.Rows[i].Cells["TinhTrang"].Value.ToString();
                txtSerial.Text = dgvCongTo.Rows[i].Cells["SoSerial"].Value.ToString();
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            dgvCongTo.DataSource = bus.Search(txtTimKiem.Text);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cbTinhTrang_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
