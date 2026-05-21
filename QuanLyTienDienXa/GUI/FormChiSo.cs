using QuanLyTienDienXa.BUS;
using QuanLyTienDienXa.DAL;
using QuanLyTienDienXa.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTienDienXa.GUI
{
    public partial class FormChiSo : Form
    {
        ChiSoDAL dal = new ChiSoDAL();
        
        ChiSoBUS bus  = new ChiSoBUS();
        public FormChiSo()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void FormChiSo_Load(object sender, EventArgs e)
        {

            LoadCongTo();
            LoadKhungGio();
            LoadChiTiet();
            LoadTrangThai();
        }
        private void LoadCongTo()
        {
            string sql = "SELECT MaCT FROM CongToDien WHERE TinhTrang='DANG_SU_DUNG'";
            cbCongTo.DataSource = DatabaseHelper.ExecuteQuery(sql);
            cbCongTo.DisplayMember = "MaCT";
            cbCongTo.ValueMember = "MaCT";
        }
        private void LoadTrangThai()
        {
            cbTrangThai.Items.Clear();
            cbTrangThai.Items.Add("DA_GHI");
            cbTrangThai.Items.Add("DA_LAP");
            cbTrangThai.Items.Add("DA_HUY");

            cbTrangThai.SelectedIndex = 0;
        }
        private void LoadKhungGio()
        {
            cbKhungGio.Items.Clear();

            cbKhungGio.Items.Add("TOAN_THOI_GIAN");
            cbKhungGio.Items.Add("BINH_THUONG");
            cbKhungGio.Items.Add("THAP_DIEM");
            cbKhungGio.Items.Add("CAO_DIEM");

            cbKhungGio.SelectedIndex = 0;
        }



        private void LoadChiTiet()
        {
            string sql = @"
            SELECT 
                cs.MaChiSo,
                cs.MaCT,
                cs.Thang,
                cs.Nam,
                ct.KhungGio,
                ct.ChiSoCu,
                ct.ChiSoMoi,
                ct.SoDienTieuThu
            FROM ChiSoDien cs
            JOIN CT_ChiSoDien ct ON cs.MaChiSo = ct.MaChiSo
            ORDER BY cs.Nam DESC, cs.Thang DESC";

            dgvChiTiet.DataSource = DatabaseHelper.ExecuteQuery(sql);
        }


      
        private void TaoMaTuDong()
        {
            if (cbCongTo.SelectedValue == null) return;
            if (string.IsNullOrEmpty(txtThang.Text) || string.IsNullOrEmpty(txtNam.Text))
                return;

            int thang = int.Parse(txtThang.Text);
            int nam = int.Parse(txtNam.Text);

            txtMaChiSo.Text = bus.GenerateMaChiSo(
                cbCongTo.SelectedValue.ToString(),
                thang,
                nam
            );
        }
        private void txtThang_TextChanged(object sender, EventArgs e)
        {
            TaoMaTuDong();
            FillChiSoCu();
        }
        private void txtThang_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số và phím backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void txtNam_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập số và phím backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }


        private void FillChiSoCu()
        {
            if (cbCongTo.SelectedValue == null) return;
            if (string.IsNullOrWhiteSpace(txtThang.Text)) return;
            if (string.IsNullOrWhiteSpace(txtNam.Text)) return;
            if (cbKhungGio.SelectedItem == null) return;

            int thang;
            int nam;

            if (!int.TryParse(txtThang.Text, out thang)) return;
            if (!int.TryParse(txtNam.Text, out nam)) return;

            if (thang < 1 || thang > 12) return;

            int chiSoCu = bus.GetChiSoCuTuDong(
                cbCongTo.SelectedValue.ToString(),
                thang,
                nam,
                cbKhungGio.Text
            );

            txtChiSoCu.Text = chiSoCu.ToString();

        }


        private void cbCongTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillChiSoCu();
        }

        private void txtNam_TextChanged(object sender, EventArgs e)
        {
            TaoMaTuDong();
            FillChiSoCu();  
        }

     
        private void cbKhungGio_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillChiSoCu();
        }

        private void dgvChiTiet_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;

            if (i >= 0)
            {
                txtMaChiSo.Text = dgvChiTiet.Rows[i].Cells["MaChiSo"].Value.ToString();
                cbCongTo.SelectedValue = dgvChiTiet.Rows[i].Cells["MaCT"].Value.ToString();
                txtThang.Text = dgvChiTiet.Rows[i].Cells["Thang"].Value.ToString();
                txtNam.Text = dgvChiTiet.Rows[i].Cells["Nam"].Value.ToString();

                txtChiSoCu.Text = dgvChiTiet.Rows[i].Cells["ChiSoCu"].Value.ToString();
                txtChiSoMoi.Text = dgvChiTiet.Rows[i].Cells["ChiSoMoi"].Value.ToString();
            }

            }

        private void btnThemCT_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaChiSo.Text))
                {
                    MessageBox.Show("Vui lòng tạo kỳ chỉ số trước.");
                    return;
                }

                if (cbCongTo.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn công tơ.");
                    return;
                }

                int thang;
                int nam;

                if (!int.TryParse(txtThang.Text, out thang))
                {
                    MessageBox.Show("Tháng phải là số nguyên.");
                    return;
                }

                if (!int.TryParse(txtNam.Text, out nam))
                {
                    MessageBox.Show("Năm phải là số nguyên.");
                    return;
                }

                if (thang < 1 || thang > 12)
                {
                    MessageBox.Show("Tháng phải từ 1 đến 12.");
                    return;
                }

                if (nam > DateTime.Now.Year)
                {
                    MessageBox.Show("Không được nhập năm tương lai.");
                    return;
                }

                int chiSoCuTuDong = bus.GetChiSoCuTuDong(
                    cbCongTo.SelectedValue.ToString(),
                    thang,
                    nam,
                    cbKhungGio.Text
                );

                txtChiSoCu.Text = chiSoCuTuDong.ToString();

                int chiSoMoi;

                if (!int.TryParse(txtChiSoMoi.Text, out chiSoMoi))
                {
                    MessageBox.Show("Chỉ số mới phải là số nguyên.");
                    return;
                }

                if (chiSoMoi < chiSoCuTuDong)
                {
                    MessageBox.Show("Chỉ số mới phải lớn hơn hoặc bằng chỉ số cũ.");
                    return;
                }

                CTChiSoDTO ct = new CTChiSoDTO()
                {
                    MaChiSo = txtMaChiSo.Text.Trim(),
                    KhungGio = cbKhungGio.Text,
                    ChiSoCu = chiSoCuTuDong,
                    ChiSoMoi = chiSoMoi
                };

                dal.InsertCT(ct);

                MessageBox.Show("Thêm chi tiết chỉ số thành công.");

                txtChiSoMoi.Clear();
                txtChiSoMoi.Focus();

                LoadChiTiet();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi thêm chi tiết chỉ số", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnThem_Click_1(object sender, EventArgs e)
        {
            int nam = int.Parse(txtNam.Text);
            int currentYear = DateTime.Now.Year;

            if (nam > currentYear)
            {
                MessageBox.Show("Không được nhập năm tương lai!");
                return;
            }


            int thang = int.Parse(txtThang.Text);

            if (thang < 1 || thang > 12)
            {
                MessageBox.Show("Tháng phải từ 1 đến 12");
                return;
            }


            DateTime now = DateTime.Now;


            if (thang == now.Month)
            {
                MessageBox.Show($"Chỉ được nhập tháng trước ({now})");
                return;
            }

            if (bus.IsExists(txtMaChiSo.Text))
            {
                MessageBox.Show("Mã chỉ số đã tồn tại!");
                return;
            }

            if (bus.Exists(cbCongTo.SelectedValue.ToString(), thang, nam))
            {
                MessageBox.Show("Kỳ này đã tồn tại!");
                return;
            }


            ChiSoDTO cs = new ChiSoDTO()
            {
                MaChiSo = txtMaChiSo.Text,
                MaCT = cbCongTo.SelectedValue.ToString(),
                Thang = thang,
                Nam = nam,
                MaNV = CurrentUser.MaNV
            };

            dal.Insert(cs);

            MessageBox.Show("Tạo kỳ chỉ số thành công");

            LoadChiTiet();

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            
        }

        private void btnLapHD_Click_1(object sender, EventArgs e)
        {
            string sql = "EXEC sp_LapHoaDonTuChiSo @Ma";

            SqlParameter[] p =
            {
                new SqlParameter("@Ma", txtMaChiSo.Text)
            };

            DatabaseHelper.ExecuteNonQuery(sql, p);

            MessageBox.Show("Đã lập hóa đơn!");

        }
    }
}
