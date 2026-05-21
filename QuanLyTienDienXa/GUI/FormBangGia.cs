using QuanLyTienDienXa.BUS;
using QuanLyTienDienXa.DTO;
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
    public partial class FormBangGia : Form
    {
        private BangGiaBUS bus = new BangGiaBUS();
        public FormBangGia()
        {
            InitializeComponent();
        }

        private void FormBangGia_Load(object sender, EventArgs e)
        {

            LoadCombo();
            SetDefaultValue();
            StyleGrid();
            LoadBangGia();

        }

        private void LoadCombo()
        {
            cboMucDichSD.Items.Clear();
            cboMucDichSD.Items.AddRange(new string[]
            {
                "SINH_HOAT",
                "KINH_DOANH",
                "SAN_XUAT",
                "HANH_CHINH"
            });

            cboKieuTinhGia.Items.Clear();
            cboKieuTinhGia.Items.AddRange(new string[]
            {
                "BAC_THANG",
                "MOT_GIA",
                "THEO_KHUNG_GIO",
                "THEO_CAP_DIEN_AP",
                "THEO_CAP_DIEN_AP_KHUNG_GIO"
            });

            cboCapDienAp.Items.Clear();
            cboCapDienAp.Items.AddRange(new string[]
            {
                "",
                "TU_110KV_TRO_LEN",
                "TU_22KV_DEN_DUOI_110KV",
                "TU_6KV_DEN_DUOI_22KV",
                "DUOI_6KV"
            });

            cboKhungGio.Items.Clear();
            cboKhungGio.Items.AddRange(new string[]
            {
                "",
                "TOAN_THOI_GIAN",
                "BINH_THUONG",
                "THAP_DIEM",
                "CAO_DIEM"
            });

            cboTrangThaiBangGia.Items.Clear();
            cboTrangThaiBangGia.Items.Add("Đang áp dụng");
            cboTrangThaiBangGia.Items.Add("Ngừng áp dụng");

            cboTrangThaiBacGia.Items.Clear();
            cboTrangThaiBacGia.Items.Add("Đang áp dụng");
            cboTrangThaiBacGia.Items.Add("Ngừng áp dụng");
        }

        private void SetDefaultValue()
        {
            cboMucDichSD.SelectedItem = "SINH_HOAT";
            cboKieuTinhGia.SelectedItem = "BAC_THANG";
            cboCapDienAp.SelectedItem = "";
            cboKhungGio.SelectedItem = "";

            cboTrangThaiBangGia.SelectedItem = "Đang áp dụng";
            cboTrangThaiBacGia.SelectedItem = "Đang áp dụng";

            dtpNgayApDung.Value = DateTime.Now;
            dtpNgayKetThuc.Value = DateTime.Now;

            numBac.Minimum = 0;
            numBac.Maximum = 100;

            numTuKWh.Minimum = 0;
            numTuKWh.Maximum = 1000000;

            numDenKWh.Minimum = 0;
            numDenKWh.Maximum = 1000000;

            numDonGia.Minimum = 0;
            numDonGia.Maximum = 100000000;
            numDonGia.DecimalPlaces = 2;
        }

        private void StyleGrid()
        {
            dgvBangGia.ReadOnly = true;
            dgvBangGia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBangGia.MultiSelect = false;
            dgvBangGia.AllowUserToAddRows = false;
            dgvBangGia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvBacGia.ReadOnly = true;
            dgvBacGia.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBacGia.MultiSelect = false;
            dgvBacGia.AllowUserToAddRows = false;
            dgvBacGia.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvBangGia.EnableHeadersVisualStyles = false;
            dgvBangGia.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
            dgvBangGia.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            dgvBacGia.EnableHeadersVisualStyles = false;
            dgvBacGia.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
            dgvBacGia.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        }

        private void LoadBangGia()
        {
            dgvBangGia.DataSource = bus.GetAllBangGia();
            DinhDangBangGia();
        }

        private void LoadBacGiaTheoBangGia()
        {
            dgvBacGia.DataSource = bus.GetBacGiaByMaBangGia(txtMaBangGia.Text.Trim());
            DinhDangBacGia();
        }

        private BangGiaDTO LayBangGiaTuForm()
        {
            bool trangThai = cboTrangThaiBangGia.Text == "Đang áp dụng";

            DateTime? ngayKetThuc = null;

            if (!trangThai)
                ngayKetThuc = dtpNgayKetThuc.Value;

            return new BangGiaDTO
            {
                MaBangGia = txtMaBangGia.Text.Trim(),
                TenBangGia = txtTenBangGia.Text.Trim(),
                MucDichSD = cboMucDichSD.Text,
                KieuTinhGia = cboKieuTinhGia.Text,
                NgayApDung = dtpNgayApDung.Value,
                NgayKetThuc = ngayKetThuc,
                TrangThai = trangThai
            };
        }

        private BacGiaDienDTO LayBacGiaTuForm()
        {
            int den = Convert.ToInt32(numDenKWh.Value);

            int? denKWh = den == 0 ? (int?)null : den;

            return new BacGiaDienDTO
            {
                MaBacGia = txtMaBacGia.Text.Trim(),
                MaBangGia = txtMaBangGia.Text.Trim(),
                Bac = Convert.ToInt32(numBac.Value) == 0 ? (int?)null : Convert.ToInt32(numBac.Value),
                TuKWh = Convert.ToInt32(numTuKWh.Value) == 0 ? (int?)null : Convert.ToInt32(numTuKWh.Value),
                DenKWh = denKWh,
                CapDienAp = string.IsNullOrWhiteSpace(cboCapDienAp.Text) ? null : cboCapDienAp.Text,
                KhungGio = string.IsNullOrWhiteSpace(cboKhungGio.Text) ? null : cboKhungGio.Text,
                DonGia = numDonGia.Value,
                TrangThai = cboTrangThaiBacGia.Text == "Đang áp dụng"
            };
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

            dgvBangGia.DataSource = bus.SearchBangGia(txtTimKiem.Text.Trim());
            DinhDangBangGia();

        }


        private void DinhDangBangGia()
        {
            if (dgvBangGia.Columns.Count == 0) return;

            dgvBangGia.Columns["MaBangGia"].HeaderText = "Mã bảng giá";
            dgvBangGia.Columns["TenBangGia"].HeaderText = "Tên bảng giá";
            dgvBangGia.Columns["MucDichSD"].HeaderText = "Mục đích";
            dgvBangGia.Columns["KieuTinhGia"].HeaderText = "Kiểu tính";
            dgvBangGia.Columns["NgayApDung"].HeaderText = "Ngày áp dụng";
            dgvBangGia.Columns["NgayKetThuc"].HeaderText = "Ngày kết thúc";
            dgvBangGia.Columns["TrangThai"].HeaderText = "Trạng thái";
        }
        private void DinhDangBacGia()
        {
            if (dgvBacGia.Columns.Count == 0) return;

            dgvBacGia.Columns["MaBacGia"].HeaderText = "Mã bậc giá";
            dgvBacGia.Columns["MaBangGia"].HeaderText = "Mã bảng giá";
            dgvBacGia.Columns["Bac"].HeaderText = "Bậc";
            dgvBacGia.Columns["TuKWh"].HeaderText = "Từ kWh";
            dgvBacGia.Columns["DenKWh"].HeaderText = "Đến kWh";
            dgvBacGia.Columns["CapDienAp"].HeaderText = "Cấp điện áp";
            dgvBacGia.Columns["KhungGio"].HeaderText = "Khung giờ";
            dgvBacGia.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvBacGia.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvBacGia.Columns["TrangThai"].HeaderText = "Trạng thái";
        }

      
        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnThemBangGia_Click(object sender, EventArgs e)
        {
            try
            {
                if (bus.InsertBangGia(LayBangGiaTuForm()))
                {
                    MessageBox.Show("Thêm bảng giá thành công.");
                    LoadBangGia();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnSuaBangGia_Click(object sender, EventArgs e)
        {
            try
            {
                if (bus.UpdateBangGia(LayBangGiaTuForm()))
                {
                    MessageBox.Show("Cập nhật bảng giá thành công.");
                    LoadBangGia();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnNgungBangGia_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Ngừng áp dụng bảng giá này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                if (bus.NgungBangGia(txtMaBangGia.Text.Trim()))
                {
                    MessageBox.Show("Đã ngừng bảng giá.");
                    LoadBangGia();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnThemBacGia_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (bus.InsertBacGia(LayBacGiaTuForm()))
                {
                    MessageBox.Show("Thêm bậc giá thành công.");
                    LoadBacGiaTheoBangGia();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnSuaBacGia_Click(object sender, EventArgs e)
        {
            try
            {
                if (bus.UpdateBacGia(LayBacGiaTuForm()))
                {
                    MessageBox.Show("Cập nhật bậc giá thành công.");
                    LoadBacGiaTheoBangGia();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnNgungBac_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Ngừng áp dụng bậc giá này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                if (bus.NgungBacGia(txtMaBacGia.Text.Trim()))
                {
                    MessageBox.Show("Đã ngừng bậc giá.");
                    LoadBacGiaTheoBangGia();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void dgvBangGia_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;

            if (i < 0) return;

            DataGridViewRow row = dgvBangGia.Rows[i];

            txtMaBangGia.Text = row.Cells["MaBangGia"].Value.ToString();
            txtTenBangGia.Text = row.Cells["TenBangGia"].Value.ToString();
            cboMucDichSD.Text = row.Cells["MucDichSD"].Value.ToString();
            cboKieuTinhGia.Text = row.Cells["KieuTinhGia"].Value.ToString();
            dtpNgayApDung.Value = Convert.ToDateTime(row.Cells["NgayApDung"].Value);

            if (row.Cells["NgayKetThuc"].Value != DBNull.Value && row.Cells["NgayKetThuc"].Value != null)
                dtpNgayKetThuc.Value = Convert.ToDateTime(row.Cells["NgayKetThuc"].Value);
            else
                dtpNgayKetThuc.Value = DateTime.Now;

            bool trangThai = Convert.ToBoolean(row.Cells["TrangThai"].Value);
            cboTrangThaiBangGia.SelectedItem = trangThai ? "Đang áp dụng" : "Ngừng áp dụng";

            LoadBacGiaTheoBangGia();

        }

        private void dgvBacGia_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;

            if (i < 0) return;

            DataGridViewRow row = dgvBacGia.Rows[i];

            txtMaBacGia.Text = row.Cells["MaBacGia"].Value.ToString();

            numBac.Value = row.Cells["Bac"].Value == DBNull.Value ? 0 : Convert.ToDecimal(row.Cells["Bac"].Value);
            numTuKWh.Value = row.Cells["TuKWh"].Value == DBNull.Value ? 0 : Convert.ToDecimal(row.Cells["TuKWh"].Value);
            numDenKWh.Value = row.Cells["DenKWh"].Value == DBNull.Value ? 0 : Convert.ToDecimal(row.Cells["DenKWh"].Value);

            cboCapDienAp.Text = row.Cells["CapDienAp"].Value == DBNull.Value ? "" : row.Cells["CapDienAp"].Value.ToString();
            cboKhungGio.Text = row.Cells["KhungGio"].Value == DBNull.Value ? "" : row.Cells["KhungGio"].Value.ToString();

            numDonGia.Value = Convert.ToDecimal(row.Cells["DonGia"].Value);

            bool trangThai = Convert.ToBoolean(row.Cells["TrangThai"].Value);
            cboTrangThaiBacGia.SelectedItem = trangThai ? "Đang áp dụng" : "Ngừng áp dụng";


        }
    }
}
