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
    public partial class FormThanhToan : Form
    {
        private ThanhToanBUS bus = new ThanhToanBUS();
        public FormThanhToan()
        {
            InitializeComponent();
        }

        private void FormThanhToan_Load(object sender, EventArgs e)
        {
            SetReadOnlyTextBox();
            StyleGrid();
            LoadData();
        }
        private void ClearThongTinHoaDon()
        {
            txtMaHoaDon.Clear();
            txtKhachHang.Clear();
            txtMaHD.Clear();
            txtThangNam.Clear();
            txtSoDien.Clear();
            txtTongTien.Clear();
            txtTrangThai.Clear();
        }
        private void LoadData()
        {
            LoadHoaDonCanThanhToan();
            LoadLichSuThanhToan();
            ClearThongTinHoaDon();
        }

        private void LoadHoaDonCanThanhToan()
        {
            dgvHDCanTT.DataSource = bus.GetHoaDonCanThanhToan();
            DinhDangDgvHDCanTT();
        }

        private void LoadLichSuThanhToan()
        {
            dgvLichSuTT.DataSource = bus.GetLichSuThanhToan();
            DinhDangDgvLichSuTT();
        }

        private void SetReadOnlyTextBox()
        {
            txtMaHoaDon.ReadOnly = true;
            txtKhachHang.ReadOnly = true;
            txtMaHD.ReadOnly = true;
            txtThangNam.ReadOnly = true;
            txtSoDien.ReadOnly = true;
            txtTongTien.ReadOnly = true;
            txtTrangThai.ReadOnly = true;
        }

        private void StyleGrid()
        {
            dgvHDCanTT.ReadOnly = true;
            dgvHDCanTT.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHDCanTT.MultiSelect = false;
            dgvHDCanTT.AllowUserToAddRows = false;
            dgvHDCanTT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvLichSuTT.ReadOnly = true;
            dgvLichSuTT.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLichSuTT.MultiSelect = false;
            dgvLichSuTT.AllowUserToAddRows = false;
            dgvLichSuTT.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvHDCanTT.EnableHeadersVisualStyles = false;
            dgvHDCanTT.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
            dgvHDCanTT.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHDCanTT.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvLichSuTT.EnableHeadersVisualStyles = false;
            dgvLichSuTT.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
            dgvLichSuTT.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLichSuTT.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void DinhDangDgvHDCanTT()
        {
            if (dgvHDCanTT.Columns.Count == 0) return;

            if (dgvHDCanTT.Columns.Contains("MaHoaDon"))
                dgvHDCanTT.Columns["MaHoaDon"].HeaderText = "Mã hóa đơn";

            if (dgvHDCanTT.Columns.Contains("MaKH"))
                dgvHDCanTT.Columns["MaKH"].HeaderText = "Mã KH";

            if (dgvHDCanTT.Columns.Contains("TenChuHo"))
                dgvHDCanTT.Columns["TenChuHo"].HeaderText = "Chủ hộ";

            if (dgvHDCanTT.Columns.Contains("MaHD"))
                dgvHDCanTT.Columns["MaHD"].HeaderText = "Mã hợp đồng";

            if (dgvHDCanTT.Columns.Contains("Thang"))
                dgvHDCanTT.Columns["Thang"].HeaderText = "Tháng";

            if (dgvHDCanTT.Columns.Contains("Nam"))
                dgvHDCanTT.Columns["Nam"].HeaderText = "Năm";

            if (dgvHDCanTT.Columns.Contains("SoDienTieuThu"))
                dgvHDCanTT.Columns["SoDienTieuThu"].HeaderText = "Số điện";

            if (dgvHDCanTT.Columns.Contains("TongTien"))
            {
                dgvHDCanTT.Columns["TongTien"].HeaderText = "Tổng tiền";
                dgvHDCanTT.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            }

            if (dgvHDCanTT.Columns.Contains("NgayLap"))
                dgvHDCanTT.Columns["NgayLap"].HeaderText = "Ngày lập";

            if (dgvHDCanTT.Columns.Contains("HanTT"))
                dgvHDCanTT.Columns["HanTT"].HeaderText = "Hạn TT";

            if (dgvHDCanTT.Columns.Contains("TrangThaiHienThi"))
                dgvHDCanTT.Columns["TrangThaiHienThi"].HeaderText = "Trạng thái";
        }

        private void DinhDangDgvLichSuTT()
        {
            if (dgvLichSuTT.Columns.Count == 0) return;

            if (dgvLichSuTT.Columns.Contains("MaThanhToan"))
                dgvLichSuTT.Columns["MaThanhToan"].HeaderText = "Mã TT";

            if (dgvLichSuTT.Columns.Contains("MaHoaDon"))
                dgvLichSuTT.Columns["MaHoaDon"].HeaderText = "Mã hóa đơn";

            if (dgvLichSuTT.Columns.Contains("MaKH"))
                dgvLichSuTT.Columns["MaKH"].HeaderText = "Mã KH";

            if (dgvLichSuTT.Columns.Contains("TenChuHo"))
                dgvLichSuTT.Columns["TenChuHo"].HeaderText = "Chủ hộ";

            if (dgvLichSuTT.Columns.Contains("MaHD"))
                dgvLichSuTT.Columns["MaHD"].HeaderText = "Mã hợp đồng";

            if (dgvLichSuTT.Columns.Contains("MaNV"))
                dgvLichSuTT.Columns["MaNV"].HeaderText = "Mã NV";

            if (dgvLichSuTT.Columns.Contains("TenNhanVien"))
                dgvLichSuTT.Columns["TenNhanVien"].HeaderText = "Nhân viên";

            if (dgvLichSuTT.Columns.Contains("SoTien"))
            {
                dgvLichSuTT.Columns["SoTien"].HeaderText = "Số tiền";
                dgvLichSuTT.Columns["SoTien"].DefaultCellStyle.Format = "N0";
            }

            if (dgvLichSuTT.Columns.Contains("NgayTT"))
                dgvLichSuTT.Columns["NgayTT"].HeaderText = "Ngày TT";

            if (dgvLichSuTT.Columns.Contains("HinhThucTT"))
                dgvLichSuTT.Columns["HinhThucTT"].HeaderText = "Hình thức";

            if (dgvLichSuTT.Columns.Contains("TrangThai"))
                dgvLichSuTT.Columns["TrangThai"].HeaderText = "Trạng thái";
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                string keyword = txtTimKiem.Text.Trim();

                dgvHDCanTT.DataSource = bus.SearchHoaDonCanThanhToan(keyword);
                DinhDangDgvHDCanTT();

                dgvLichSuTT.DataSource = bus.SearchLichSuThanhToan(keyword);
                DinhDangDgvLichSuTT();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi tìm kiếm",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }


        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadData();
        }

        private void dgvHDCanTT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;

            if (i < 0) return;

            DataGridViewRow row = dgvHDCanTT.Rows[i];

            txtMaHoaDon.Text = row.Cells["MaHoaDon"].Value.ToString();
            txtKhachHang.Text = row.Cells["TenChuHo"].Value.ToString();
            txtMaHD.Text = row.Cells["MaHD"].Value.ToString();

            string thang = row.Cells["Thang"].Value.ToString();
            string nam = row.Cells["Nam"].Value.ToString();
            txtThangNam.Text = thang + "/" + nam;

            txtSoDien.Text = row.Cells["SoDienTieuThu"].Value.ToString();
            txtTongTien.Text = FormatMoney(row.Cells["TongTien"].Value);
            txtTrangThai.Text = row.Cells["TrangThaiHienThi"].Value.ToString();


        }

        private void dgvLichSuTT_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;

            if (i < 0) return;

            DataGridViewRow row = dgvLichSuTT.Rows[i];

            txtMaHoaDon.Text = row.Cells["MaHoaDon"].Value.ToString();
            txtKhachHang.Text = row.Cells["TenChuHo"].Value.ToString();
            txtMaHD.Text = row.Cells["MaHD"].Value.ToString();

            // Lịch sử thanh toán không lấy trực tiếp tháng/năm,
            // nếu muốn hiển thị tháng/năm thì cần join thêm HoaDon.Thang, HoaDon.Nam trong DAL.
            txtSoDien.Clear();

            txtTongTien.Text = FormatMoney(row.Cells["SoTien"].Value);
            txtTrangThai.Text = row.Cells["TrangThai"].Value.ToString();

            // Nếu muốn có tháng/năm trong lịch sử, xem phần ghi chú bên dưới.
            txtThangNam.Clear();
        }
        private void dgvHDCanTT_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            if (!dgvHDCanTT.Columns.Contains("TrangThaiHienThi")) return;

            object value = dgvHDCanTT.Rows[e.RowIndex].Cells["TrangThaiHienThi"].Value;
            if (value == null) return;

            string trangThai = value.ToString();

            if (trangThai == "Quá hạn")
            {
                dgvHDCanTT.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
            }
            else
            {
                dgvHDCanTT.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 210);
            }

        }
        private void dgvLichSuTT_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            if (!dgvLichSuTT.Columns.Contains("TrangThai")) return;

            object value = dgvLichSuTT.Rows[e.RowIndex].Cells["TrangThai"].Value;
            if (value == null) return;

            string trangThai = value.ToString();

            if (trangThai == "HIEU_LUC")
            {
                dgvLichSuTT.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
            }
            else if (trangThai == "DA_HUY")
            {
                dgvLichSuTT.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);

            }
        }
        private string FormatMoney(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return "0 VNĐ";
            }

            decimal money = Convert.ToDecimal(value);

            return money.ToString("N0")+"VNĐ";
        }

    }
}
