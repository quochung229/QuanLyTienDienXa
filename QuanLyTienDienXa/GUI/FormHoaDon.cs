using QuanLyTienDienXa.BUS;
using QuanLyTienDienXa.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using ClosedXML.Excel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTienDienXa.GUI
{
    public partial class FormHoaDon : Form
    {
        private HoaDonBUS bus = new HoaDonBUS();

        public FormHoaDon()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void FormHoaDon_Load(object sender, EventArgs e)
        {
            LoadHinhThucThanhToan();
            
            StyleGrid();
            LoadData();
        }
        private void LoadData()
        {
            try
            {
                dgvHoaDon.DataSource = bus.GetAll();
                DinhDangCotHoaDon();
                AnCotKhongCanThiet();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi tải danh sách hóa đơn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void LoadHinhThucThanhToan()
        {
            cboHinhThucTT.Items.Clear();

            cboHinhThucTT.Items.Add("TIEN_MAT");
            cboHinhThucTT.Items.Add("CHUYEN_KHOAN");
            cboHinhThucTT.Items.Add("VI_DIEN_TU");
            cboHinhThucTT.Items.Add("THU_HO");

            cboHinhThucTT.SelectedIndex = 0;
        }

        

        private void StyleGrid()
        {
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.MultiSelect = false;
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvCTHoaDon.ReadOnly = true;
            dgvCTHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCTHoaDon.MultiSelect = false;
            dgvCTHoaDon.AllowUserToAddRows = false;
            dgvCTHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvHoaDon.EnableHeadersVisualStyles = false;
            dgvHoaDon.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
            dgvHoaDon.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHoaDon.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            dgvCTHoaDon.EnableHeadersVisualStyles = false;
            dgvCTHoaDon.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
            dgvCTHoaDon.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCTHoaDon.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void AnCotKhongCanThiet()
        {
            if (dgvHoaDon.Columns.Count == 0) return;

            // Vì nghiệp vụ của bạn thanh toán 1 lần toàn bộ, không cần hiển thị công nợ trên form.
            if (dgvHoaDon.Columns.Contains("TongDaThanhToan"))
                dgvHoaDon.Columns["TongDaThanhToan"].Visible = false;

            if (dgvHoaDon.Columns.Contains("SoTienConNo"))
                dgvHoaDon.Columns["SoTienConNo"].Visible = false;

            // Có thể ẩn địa chỉ nếu bảng quá rộng.
            if (dgvHoaDon.Columns.Contains("DiaChi"))
                dgvHoaDon.Columns["DiaChi"].Visible = false;
        }

        private void DinhDangCotHoaDon()
        {
            if (dgvHoaDon.Columns.Count == 0) return;

            if (dgvHoaDon.Columns.Contains("MaHoaDon"))
                dgvHoaDon.Columns["MaHoaDon"].HeaderText = "Mã hóa đơn";

            if (dgvHoaDon.Columns.Contains("MaKH"))
                dgvHoaDon.Columns["MaKH"].HeaderText = "Mã KH";

            if (dgvHoaDon.Columns.Contains("TenChuHo"))
                dgvHoaDon.Columns["TenChuHo"].HeaderText = "Chủ hộ";

            if (dgvHoaDon.Columns.Contains("MaHD"))
                dgvHoaDon.Columns["MaHD"].HeaderText = "Mã hợp đồng";

            if (dgvHoaDon.Columns.Contains("MucDichSD"))
                dgvHoaDon.Columns["MucDichSD"].HeaderText = "Mục đích";

            if (dgvHoaDon.Columns.Contains("Thang"))
                dgvHoaDon.Columns["Thang"].HeaderText = "Tháng";

            if (dgvHoaDon.Columns.Contains("Nam"))
                dgvHoaDon.Columns["Nam"].HeaderText = "Năm";

            if (dgvHoaDon.Columns.Contains("SoDienTieuThu"))
                dgvHoaDon.Columns["SoDienTieuThu"].HeaderText = "Số điện";

            if (dgvHoaDon.Columns.Contains("TienDien"))
            {
                dgvHoaDon.Columns["TienDien"].HeaderText = "Tiền điện";
                dgvHoaDon.Columns["TienDien"].DefaultCellStyle.Format = "N0";
            }

            if (dgvHoaDon.Columns.Contains("TienThue"))
            {
                dgvHoaDon.Columns["TienThue"].HeaderText = "Tiền thuế";
                dgvHoaDon.Columns["TienThue"].DefaultCellStyle.Format = "N0";
            }

            if (dgvHoaDon.Columns.Contains("TongTien"))
            {
                dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền";
                dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            }

            if (dgvHoaDon.Columns.Contains("NgayLap"))
                dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày lập";

            if (dgvHoaDon.Columns.Contains("HanTT"))
                dgvHoaDon.Columns["HanTT"].HeaderText = "Hạn thanh toán";

            if (dgvHoaDon.Columns.Contains("TrangThaiHienThi"))
                dgvHoaDon.Columns["TrangThaiHienThi"].HeaderText = "Trạng thái";
        }

        private void DinhDangCotCTHoaDon()
        {
            if (dgvCTHoaDon.Columns.Count == 0) return;

            if (dgvCTHoaDon.Columns.Contains("MaCTHD"))
                dgvCTHoaDon.Columns["MaCTHD"].HeaderText = "Mã CT";

            if (dgvCTHoaDon.Columns.Contains("MaHoaDon"))
                dgvCTHoaDon.Columns["MaHoaDon"].HeaderText = "Mã hóa đơn";

            if (dgvCTHoaDon.Columns.Contains("MaBacGia"))
                dgvCTHoaDon.Columns["MaBacGia"].HeaderText = "Mã bậc giá";

            if (dgvCTHoaDon.Columns.Contains("Bac"))
                dgvCTHoaDon.Columns["Bac"].HeaderText = "Bậc";

            if (dgvCTHoaDon.Columns.Contains("SoKWhTinh"))
                dgvCTHoaDon.Columns["SoKWhTinh"].HeaderText = "Số kWh";

            if (dgvCTHoaDon.Columns.Contains("DonGia"))
            {
                dgvCTHoaDon.Columns["DonGia"].HeaderText = "Đơn giá";
                dgvCTHoaDon.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            }

            if (dgvCTHoaDon.Columns.Contains("ThanhTien"))
            {
                dgvCTHoaDon.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvCTHoaDon.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            }
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaChiSo.Text))
                {
                    MessageBox.Show(
                        "Vui lòng nhập mã chỉ số cần lập hóa đơn.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                bus.LapHoaDonTuChiSo(txtMaChiSo.Text.Trim());

                MessageBox.Show(
                    "Lập hóa đơn thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtMaChiSo.Clear();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi lập hóa đơn",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }


        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                dgvHoaDon.DataSource = bus.Search(txtTimKiem.Text.Trim());
                DinhDangCotHoaDon();
                AnCotKhongCanThiet();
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
            txtMaChiSo.Clear();
            ClearThongTinHoaDon();
            dgvCTHoaDon.DataSource = null;

            LoadData();


        }

        private void dgvHoaDon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.RowIndex;

            if (i < 0) return;

            DataGridViewRow row = dgvHoaDon.Rows[i];

            txtMaHoaDon.Text = row.Cells["MaHoaDon"].Value.ToString();
            txtMaKH.Text = row.Cells["MaKH"].Value.ToString();
            txtKhachHang.Text = row.Cells["TenChuHo"].Value.ToString();
            txtMaHD.Text = row.Cells["MaHD"].Value.ToString();
            txtThangNam.Text = row.Cells["Thang"].Value.ToString();

            txtSoDien.Text = row.Cells["SoDienTieuThu"].Value.ToString();

            txtTienDien.Text = FormatMoney(row.Cells["TienDien"].Value);
            txtTienThue.Text = FormatMoney(row.Cells["TienThue"].Value);
            txtTongTien.Text = FormatMoney(row.Cells["TongTien"].Value);

            // Thanh toán toàn bộ tổng tiền.
            txtTongTienTT.Text = txtTongTien.Text;

            txtTrangThai.Text = row.Cells["TrangThaiHienThi"].Value.ToString();

            LoadChiTietHoaDon(txtMaHoaDon.Text);
        }


             private void LoadChiTietHoaDon(string maHoaDon)
                {
                try
                {
                    dgvCTHoaDon.DataSource = bus.GetChiTietHoaDon(maHoaDon);
                    DinhDangCotCTHoaDon();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Lỗi tải chi tiết hóa đơn",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }


        }

        
        private void dgvHoaDon_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (dgvHoaDon.Columns.Contains("TrangThaiHienThi"))
            {

                if (!dgvHoaDon.Columns.Contains("TrangThaiHienThi")) return;

                object value = dgvHoaDon.Rows[e.RowIndex].Cells["TrangThaiHienThi"].Value;

                if (value == null) return;

                string trangThai = value.ToString();

                if (trangThai == "Đã thanh toán")
                {
                    dgvHoaDon.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                }
                else if (trangThai == "Quá hạn")
                {
                    dgvHoaDon.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                }
                else
                {
                    dgvHoaDon.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 210);
                }
            }
        }

        private string FormatMoney(object value)
        {
            if (value == null || value == DBNull.Value)
                return "0";

            decimal money = Convert.ToDecimal(value);
            return money.ToString("N0");
        }

        private decimal ParseMoney(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return 0;

            text = text.Replace(",", "")
                       .Replace(".", "")
                       .Replace(" VNĐ", "")
                       .Trim();

            decimal value;
            decimal.TryParse(text, out value);

            return value;
        }

        private void ClearThongTinHoaDon()
        {
            txtMaHoaDon.Clear();
            txtMaKH.Clear();
            txtKhachHang.Clear();
            txtMaHD.Clear();
            txtThangNam.Clear();
           
            txtSoDien.Clear();
            txtTienDien.Clear();
            txtTienThue.Clear();
            txtTongTien.Clear();
            txtTongTienTT.Clear();
            txtTrangThai.Clear();
         
        }

        private void btnThanhToan_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaHoaDon.Text))
                {
                    MessageBox.Show(
                        "Vui lòng chọn hóa đơn cần thanh toán.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                if (txtTrangThai.Text == "Đã thanh toán")
                {
                    MessageBox.Show(
                        "Hóa đơn này đã được thanh toán.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                decimal tongTien = ParseMoney(txtTongTien.Text);

                if (tongTien <= 0)
                {
                    MessageBox.Show(
                        "Tổng tiền hóa đơn không hợp lệ.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Xác nhận thanh toán toàn bộ hóa đơn này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes)
                    return;

                bool ok = bus.ThanhToanHoaDon(
                    txtMaHoaDon.Text,
                    CurrentUser.MaNV,
                    tongTien.ToString(),
                    cboHinhThucTT.Text

                );

                if (ok)
                {
                    MessageBox.Show(
                        "Thanh toán thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadData();

                    // Sau khi refresh, thông tin cũ có thể thay đổi trạng thái,
                    // nên clear thông tin để tránh người dùng nhìn dữ liệu cũ.
                    ClearThongTinHoaDon();
                    dgvCTHoaDon.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi thanh toán",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaHoaDon.Text))
                {
                    MessageBox.Show(
                        "Vui lòng chọn hóa đơn cần xuất.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Excel Workbook|*.xlsx";
                saveFileDialog.Title = "Lưu hóa đơn";
                saveFileDialog.FileName = "HoaDon_" + txtMaHoaDon.Text + ".xlsx";

                if (saveFileDialog.ShowDialog() != DialogResult.OK)
                    return;

                using (XLWorkbook workbook = new XLWorkbook())
                {
                    var ws = workbook.Worksheets.Add("HoaDon");

                    
                    ws.Cell("A1").Value = "HÓA ĐƠN TIỀN ĐIỆN";
                    ws.Range("A1:E1").Merge();
                    ws.Cell("A1").Style.Font.Bold = true;
                    ws.Cell("A1").Style.Font.FontSize = 16;
                    ws.Cell("A1").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    ws.Cell("A2").Value = "Hệ thống quản lý tiền điện xã";
                    ws.Range("A2:E2").Merge();
                    ws.Cell("A2").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;


                    int row = 4;

                    ws.Cell(row, 1).Value = "Mã hóa đơn:";
                    ws.Cell(row, 2).Value = txtMaHoaDon.Text;

                    ws.Cell(row, 4).Value = "Trạng thái:";
                    ws.Cell(row, 5).Value = txtTrangThai.Text;

                    row++;

                    ws.Cell(row, 1).Value = "Khách hàng:";
                    ws.Cell(row, 2).Value = txtKhachHang.Text;

                    ws.Cell(row, 4).Value = "Mã hợp đồng:";
                    ws.Cell(row, 5).Value = txtMaHD.Text;

                    row++;

                   

                    ws.Cell(row, 1).Value = "Số điện tiêu thụ:";
                    ws.Cell(row, 2).Value = txtSoDien.Text + " kWh";

                    row += 2;

                 
                    ws.Cell(row, 1).Value = "CHI TIẾT TÍNH TIỀN";
                    ws.Range(row, 1, row, 5).Merge();
                    ws.Cell(row, 1).Style.Font.Bold = true;
                    ws.Cell(row, 1).Style.Fill.BackgroundColor = XLColor.LightBlue;

                    row++;

                    ws.Cell(row, 1).Value = "Bậc";
                    ws.Cell(row, 2).Value = "Mã bậc giá";
                    ws.Cell(row, 3).Value = "Số kWh tính";
                    ws.Cell(row, 4).Value = "Đơn giá";
                    ws.Cell(row, 5).Value = "Thành tiền";

                    ws.Range(row, 1, row, 5).Style.Font.Bold = true;
                    ws.Range(row, 1, row, 5).Style.Fill.BackgroundColor = XLColor.LightGray;
                    ws.Range(row, 1, row, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    row++;

                    foreach (DataGridViewRow dgvRow in dgvCTHoaDon.Rows)
                    {
                        if (dgvRow.IsNewRow) continue;

                        ws.Cell(row, 1).Value = dgvRow.Cells["Bac"].Value?.ToString();
                        ws.Cell(row, 2).Value = dgvRow.Cells["MaBacGia"].Value?.ToString();

                        ws.Cell(row, 3).Value = Convert.ToInt32(dgvRow.Cells["SoKWhTinh"].Value);
                        ws.Cell(row, 4).Value = Convert.ToDecimal(dgvRow.Cells["DonGia"].Value);
                        ws.Cell(row, 5).Value = Convert.ToDecimal(dgvRow.Cells["ThanhTien"].Value);

                        ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0";
                        ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0";

                        row++;
                    }

                    row++;

                    // ==========================
                    // TỔNG TIỀN
                    // ==========================
                    ws.Cell(row, 4).Value = "Tiền điện:";
                    ws.Cell(row, 5).Value = ParseMoney(txtTienDien.Text);
                    ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0";

                    row++;

                    ws.Cell(row, 4).Value = "Tiền thuế:";
                    ws.Cell(row, 5).Value = ParseMoney(txtTienThue.Text);
                    ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0";

                    row++;

                    ws.Cell(row, 4).Value = "Tổng tiền:";
                    ws.Cell(row, 5).Value = ParseMoney(txtTongTien.Text);
                    ws.Cell(row, 4).Style.Font.Bold = true;
                    ws.Cell(row, 5).Style.Font.Bold = true;
                    ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0";

                    row += 2;

                    ws.Cell(row, 1).Value = "Ngày xuất:";
                    ws.Cell(row, 2).Value = DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                  
                    ws.Columns().AdjustToContents();

                    ws.RangeUsed().Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    ws.RangeUsed().Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    workbook.SaveAs(saveFileDialog.FileName);
                }

                MessageBox.Show(
                    "Xuất hóa đơn Excel thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi xuất Excel",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

        }
    }
}

