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
    public partial class FormHopDong : Form
    {
        private HopDongDienBUS bus = new HopDongDienBUS();
        public FormHopDong()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void FormHopDong_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            SetDefaultValue();
            StyleGrid();
            LoadData();
        }
        private void LoadData()
        {
            try
            {
                dgvHopDong.DataSource = bus.GetAll();
                DinhDangCot();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải hợp đồng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBox()
        {
            LoadKhachHang();
            LoadMucDichSD();
            LoadCapDienAp();
            LoadHinhThucTT();
            LoadTrangThai();
        }

        private void LoadKhachHang()
        {
            cboKhachHang.DataSource = bus.GetKhachHangDangSuDung();
            cboKhachHang.DisplayMember = "HienThi";
            cboKhachHang.ValueMember = "MaKH";
        }

        private void LoadMucDichSD()
        {
            cboMucDichSD.Items.Clear();
            cboMucDichSD.Items.Add("SINH_HOAT");
            cboMucDichSD.Items.Add("KINH_DOANH");
            cboMucDichSD.Items.Add("SAN_XUAT");
            cboMucDichSD.Items.Add("HANH_CHINH");
            cboMucDichSD.SelectedIndex = 0;
        }

        private void LoadCapDienAp()
        {
            cboCapDienAp.Items.Clear();
            cboCapDienAp.Items.Add("TU_110KV_TRO_LEN");
            cboCapDienAp.Items.Add("TU_22KV_DEN_DUOI_110KV");
            cboCapDienAp.Items.Add("TU_6KV_DEN_DUOI_22KV");
            cboCapDienAp.Items.Add("DUOI_6KV");
            cboCapDienAp.SelectedItem = "DUOI_6KV";
        }

        private void LoadHinhThucTT()
        {
            cboHinhThucTT.Items.Clear();
            cboHinhThucTT.Items.Add("TIEN_MAT");
            cboHinhThucTT.Items.Add("CHUYEN_KHOAN");
            cboHinhThucTT.Items.Add("VI_DIEN_TU");
            cboHinhThucTT.Items.Add("THU_HO");
            cboHinhThucTT.SelectedItem = "TIEN_MAT";
        }

        private void LoadTrangThai()
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("DANG_HIEU_LUC");
            cboTrangThai.Items.Add("TAM_NGUNG");
            cboTrangThai.Items.Add("DA_THANH_LY");
            cboTrangThai.Items.Add("DA_HUY");
            cboTrangThai.SelectedItem = "DANG_HIEU_LUC";
        }

        private void SetDefaultValue()
        {
            dtpNgayKy.Value = DateTime.Now;
            dtpNgayBatDau.Value = DateTime.Now;
            dtpNgayKetThuc.Value = DateTime.Now;

           
            dtpNgayKetThuc.Enabled = false;

            numSoHoDungChung.Minimum = 1;
            numSoHoDungChung.Value = 1;
        }

        private void StyleGrid()
        {
            dgvHopDong.ReadOnly = true;
            dgvHopDong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHopDong.MultiSelect = false;
            dgvHopDong.AllowUserToAddRows = false;
            dgvHopDong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvHopDong.EnableHeadersVisualStyles = false;
            dgvHopDong.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
            dgvHopDong.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHopDong.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void DinhDangCot()
        {
            if (dgvHopDong.Columns.Count == 0) return;

            if (dgvHopDong.Columns.Contains("MaHD"))
                dgvHopDong.Columns["MaHD"].HeaderText = "Mã HĐ";

            if (dgvHopDong.Columns.Contains("MaKH"))
                dgvHopDong.Columns["MaKH"].HeaderText = "Mã KH";

            if (dgvHopDong.Columns.Contains("TenChuHo"))
                dgvHopDong.Columns["TenChuHo"].HeaderText = "Chủ hộ";

            if (dgvHopDong.Columns.Contains("NgayKy"))
                dgvHopDong.Columns["NgayKy"].HeaderText = "Ngày ký";

            if (dgvHopDong.Columns.Contains("NgayBatDau"))
                dgvHopDong.Columns["NgayBatDau"].HeaderText = "Ngày bắt đầu";

            if (dgvHopDong.Columns.Contains("NgayKetThuc"))
                dgvHopDong.Columns["NgayKetThuc"].HeaderText = "Ngày kết thúc";

            if (dgvHopDong.Columns.Contains("DiaDiem"))
                dgvHopDong.Columns["DiaDiem"].HeaderText = "Địa điểm";

            if (dgvHopDong.Columns.Contains("MucDichSD"))
                dgvHopDong.Columns["MucDichSD"].HeaderText = "Mục đích";

            if (dgvHopDong.Columns.Contains("CapDienAp"))
                dgvHopDong.Columns["CapDienAp"].HeaderText = "Cấp điện áp";

            if (dgvHopDong.Columns.Contains("SoHoDungChung"))
                dgvHopDong.Columns["SoHoDungChung"].HeaderText = "Số hộ";

            if (dgvHopDong.Columns.Contains("HinhThucTT"))
                dgvHopDong.Columns["HinhThucTT"].HeaderText = "Hình thức TT";

            if (dgvHopDong.Columns.Contains("TrangThai"))
                dgvHopDong.Columns["TrangThai"].HeaderText = "Trạng thái";

            if (dgvHopDong.Columns.Contains("MaSoThue"))
                dgvHopDong.Columns["MaSoThue"].HeaderText = "Mã số thuế";
        }

        private HopDongDienDTO LayDuLieuTuForm()
        {
            DateTime? ngayKetThuc = null;

            

            return new HopDongDienDTO
            {
                MaHD = txtMaHD.Text.Trim(),
                MaKH = cboKhachHang.SelectedValue == null ? "" : cboKhachHang.SelectedValue.ToString(),
                NgayKy = dtpNgayKy.Value,
                NgayBatDau = dtpNgayBatDau.Value,
                NgayKetThuc = ngayKetThuc,
                DiaDiem = txtDiaDiem.Text.Trim(),
                MucDichSD = cboMucDichSD.Text,
                CapDienAp = cboCapDienAp.Text,
                SoHoDungChung = Convert.ToInt32(numSoHoDungChung.Value),
                HinhThucTT = cboHinhThucTT.Text,
                TrangThai = cboTrangThai.Text,
                MaSoThue = txtMaSoThue.Text.Trim()
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                HopDongDienDTO hd = LayDuLieuTuForm();

                bool ok = bus.Insert(hd);

                if (ok)
                {
                    MessageBox.Show("Thêm hợp đồng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    LamMoiNhapLieu();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi thêm hợp đồng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                HopDongDienDTO hd = LayDuLieuTuForm();

                bool ok = bus.Update(hd);

                if (ok)
                {
                    MessageBox.Show("Cập nhật hợp đồng thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi sửa hợp đồng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnNgung_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaHD.Text))
                {
                    MessageBox.Show("Vui lòng chọn hợp đồng.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn tạm ngừng hợp đồng này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes) return;

                bool ok = bus.TamNgung(txtMaHD.Text.Trim());

                if (ok)
                {
                    MessageBox.Show("Tạm ngừng hợp đồng thành công.");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tạm ngừng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnThanhLy_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaHD.Text))
                {
                    MessageBox.Show("Vui lòng chọn hợp đồng.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn thanh lý hợp đồng này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes) return;

                bool ok = bus.ThanhLy(txtMaHD.Text.Trim());

                if (ok)
                {
                    MessageBox.Show("Thanh lý hợp đồng thành công.");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi thanh lý", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaHD.Text))
                {
                    MessageBox.Show("Vui lòng chọn hợp đồng.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn hủy hợp đồng này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result != DialogResult.Yes) return;

                bool ok = bus.Huy(txtMaHD.Text.Trim());

                if (ok)
                {
                    MessageBox.Show("Hủy hợp đồng thành công.");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi hủy hợp đồng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                dgvHopDong.DataSource = bus.Search(txtTimKiem.Text.Trim());
                DinhDangCot();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadData();
        }

        private void dgvHopDong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;

            if (i < 0) return;

            DataGridViewRow row = dgvHopDong.Rows[i];

            txtMaHD.Text = row.Cells["MaHD"].Value.ToString();

            string maKH = row.Cells["MaKH"].Value.ToString();
            cboKhachHang.SelectedValue = maKH;

            dtpNgayKy.Value = Convert.ToDateTime(row.Cells["NgayKy"].Value);
            dtpNgayBatDau.Value = Convert.ToDateTime(row.Cells["NgayBatDau"].Value);

            if (row.Cells["NgayKetThuc"].Value == DBNull.Value || row.Cells["NgayKetThuc"].Value == null)
            {
                
                dtpNgayKetThuc.Enabled = false;
                dtpNgayKetThuc.Value = DateTime.Now;
            }
            else
            {
                
                dtpNgayKetThuc.Enabled = true;
                dtpNgayKetThuc.Value = Convert.ToDateTime(row.Cells["NgayKetThuc"].Value);
            }

            txtDiaDiem.Text = row.Cells["DiaDiem"].Value == DBNull.Value ? "" : row.Cells["DiaDiem"].Value.ToString();
            cboMucDichSD.Text = row.Cells["MucDichSD"].Value.ToString();
            cboCapDienAp.Text = row.Cells["CapDienAp"].Value.ToString();
            numSoHoDungChung.Value = Convert.ToDecimal(row.Cells["SoHoDungChung"].Value);
            cboHinhThucTT.Text = row.Cells["HinhThucTT"].Value.ToString();
            cboTrangThai.Text = row.Cells["TrangThai"].Value.ToString();

            txtMaSoThue.Text = row.Cells["MaSoThue"].Value == DBNull.Value ? "": row.Cells["MaSoThue"].Value.ToString();
        }
        private void LamMoiNhapLieu()
        {
            txtMaHD.Clear();

            if (cboKhachHang.Items.Count > 0)
                cboKhachHang.SelectedIndex = 0;

            dtpNgayKy.Value = DateTime.Now;
            dtpNgayBatDau.Value = DateTime.Now;
            dtpNgayKetThuc.Value = DateTime.Now;
            
            dtpNgayKetThuc.Enabled = false;

            txtDiaDiem.Clear();

            cboMucDichSD.SelectedItem = "SINH_HOAT";
            cboCapDienAp.SelectedItem = "DUOI_6KV";
            numSoHoDungChung.Value = 1;
            cboHinhThucTT.SelectedItem = "TIEN_MAT";
            cboTrangThai.SelectedItem = "DANG_HIEU_LUC";

            txtMaSoThue.Clear();
        }

        private void cboMucDichSD_SelectedIndexChanged(object sender, EventArgs e)
        {
            XuLyMaSoThueTheoMucDich();

        }
        private void XuLyMaSoThueTheoMucDich()
        {
            string mucDich = cboMucDichSD.Text;

            if (mucDich == "SINH_HOAT")
            {
                txtMaSoThue.Clear();
                txtMaSoThue.Enabled = false;
                txtMaSoThue.BackColor = Color.LightGray;
            }
            else
            {
                txtMaSoThue.Enabled = true;
                txtMaSoThue.BackColor = Color.White;
            }
        }

    }
}

