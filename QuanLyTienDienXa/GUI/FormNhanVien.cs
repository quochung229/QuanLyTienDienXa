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
    public partial class FormNhanVien : Form
    {
        private NhanVienBUS bus = new NhanVienBUS();
        public FormNhanVien()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            LoadCombo();
            SetDefaultValue();
            StyleGrid();
            LoadData();
        }
        private void LoadCombo()
        {
            cboVaiTro.Items.Clear();
            cboVaiTro.Items.Add("ADMIN");
            cboVaiTro.Items.Add("NHAN_VIEN");

            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Hoạt động");
            cboTrangThai.Items.Add("Khóa");
        }

        private void SetDefaultValue()
        {
            cboVaiTro.SelectedItem = "NHAN_VIEN";
            cboTrangThai.SelectedItem = "Hoạt động";
        }

        private void StyleGrid()
        {
            dgvNhanVien.ReadOnly = true;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.MultiSelect = false;
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvNhanVien.EnableHeadersVisualStyles = false;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 119, 182);
            dgvNhanVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void LoadData()
        {
            dgvNhanVien.DataSource = bus.GetAll();
            DinhDangCot();
        }

        private void DinhDangCot()
        {
            if (dgvNhanVien.Columns.Count == 0) return;

            if (dgvNhanVien.Columns.Contains("MaNV"))
                dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";

            if (dgvNhanVien.Columns.Contains("TenDangNhap"))
                dgvNhanVien.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";

            if (dgvNhanVien.Columns.Contains("HoTen"))
                dgvNhanVien.Columns["HoTen"].HeaderText = "Họ tên";

            if (dgvNhanVien.Columns.Contains("NgayTao"))
                dgvNhanVien.Columns["NgayTao"].HeaderText = "Ngày tạo";

            if (dgvNhanVien.Columns.Contains("SDT"))
                dgvNhanVien.Columns["SDT"].HeaderText = "SĐT";

            if (dgvNhanVien.Columns.Contains("Email"))
                dgvNhanVien.Columns["Email"].HeaderText = "Email";

            if (dgvNhanVien.Columns.Contains("VaiTro"))
                dgvNhanVien.Columns["VaiTro"].HeaderText = "Vai trò";

            if (dgvNhanVien.Columns.Contains("TrangThai"))
                dgvNhanVien.Columns["TrangThai"].HeaderText = "Trạng thái";
        }

        private NhanVienDTO LayDuLieuTuForm()
        {
            return new NhanVienDTO
            {
                MaNV = txtMaNV.Text.Trim(),
                TenDangNhap = txtTenDangNhap.Text.Trim(),
                MatKhau = txtMatKhau.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                VaiTro = cboVaiTro.Text,
                TrangThai = cboTrangThai.Text == "Hoạt động"
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {

            try
            {
                if (bus.Insert(LayDuLieuTuForm()))
                {
                    MessageBox.Show(
                        "Thêm nhân viên thành công.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadData();
                    LamMoiNhapLieu();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi thêm nhân viên",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

        }

        private void btnSua_Click(object sender, EventArgs e)
        {

            try
            {
                if (bus.Update(LayDuLieuTuForm()))
                {
                    MessageBox.Show(
                        "Cập nhật nhân viên thành công.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi sửa nhân viên",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

        }

        private void btnKhoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần khóa.");
                    return;
                }

                if (CurrentUser.MaNV == txtMaNV.Text.Trim())
                {
                    MessageBox.Show("Không thể tự khóa tài khoản đang đăng nhập.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Bạn có chắc chắn muốn khóa tài khoản này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes) return;

                if (bus.KhoaTaiKhoan(txtMaNV.Text.Trim()))
                {
                    MessageBox.Show(
                        "Khóa tài khoản thành công.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadData();
                    LamMoiNhapLieu();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi khóa tài khoản",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }


        }

        private void btnMo_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần mở khóa.");
                    return;
                }

                if (bus.MoKhoaTaiKhoan(txtMaNV.Text.Trim()))
                {
                    MessageBox.Show(
                        "Mở khóa tài khoản thành công.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LoadData();
                    LamMoiNhapLieu();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi mở khóa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }


        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNV.Text))
                {
                    MessageBox.Show("Vui lòng chọn nhân viên cần đổi mật khẩu.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu mới vào ô mật khẩu.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Xác nhận đổi mật khẩu cho nhân viên này?",
                    "Xác nhận",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes) return;

                if (bus.DoiMatKhau(txtMaNV.Text.Trim(), txtMatKhau.Text.Trim()))
                {
                    MessageBox.Show(
                        "Đổi mật khẩu thành công.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    txtMatKhau.Clear();
                }
            }
        
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Lỗi đổi mật khẩu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }


        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {

            LamMoiNhapLieu();
            LoadData();

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {

            try
            {
                string keyword = txtTimKiem.Text.Trim();

                dgvNhanVien.DataSource = bus.Search(keyword);
                DinhDangCot();

                // Sau khi bấm tìm kiếm thì tự xóa nội dung ô tìm kiếm
                txtTimKiem.Clear();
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
        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                btnTimKiem.PerformClick();
            }

        }

        private void dgvNhanVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            int i = e.RowIndex;

            if (i < 0) return;

            DataGridViewRow row = dgvNhanVien.Rows[i];

            txtMaNV.Text = row.Cells["MaNV"].Value.ToString();
            txtTenDangNhap.Text = row.Cells["TenDangNhap"].Value.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value.ToString();

            txtSDT.Text = row.Cells["SDT"].Value == DBNull.Value
                ? ""
                : row.Cells["SDT"].Value.ToString();

            txtEmail.Text = row.Cells["Email"].Value == DBNull.Value
                ? ""
                : row.Cells["Email"].Value.ToString();

            cboVaiTro.Text = row.Cells["VaiTro"].Value.ToString();

            bool trangThai = Convert.ToBoolean(row.Cells["TrangThai"].Value);
            cboTrangThai.SelectedItem = trangThai ? "Hoạt động" : "Khóa";

            // Không load mật khẩu lên form để tránh lộ mật khẩu
            txtMatKhau.Clear();

        }
        private void dgvNhanVien_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

            if (!dgvNhanVien.Columns.Contains("TrangThai")) return;

            object value = dgvNhanVien.Rows[e.RowIndex].Cells["TrangThai"].Value;

            if (value == null || value == DBNull.Value) return;

            bool trangThai = Convert.ToBoolean(value);

            if (trangThai)
            {
                dgvNhanVien.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                    Color.FromArgb(220, 255, 220);
            }
            else
            {
                dgvNhanVien.Rows[e.RowIndex].DefaultCellStyle.BackColor =
                    Color.FromArgb(255, 220, 220);
            }
        }
        private void LamMoiNhapLieu()
        {
            txtMaNV.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            txtHoTen.Clear();
            txtSDT.Clear();
            txtEmail.Clear();

            cboVaiTro.SelectedItem = "NHAN_VIEN";
            cboTrangThai.SelectedItem = "Hoạt động";

            txtMaNV.Focus();
        }

    }
}
