using QuanLyTienDienXa.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FontAwesome.Sharp;
using System.Windows.Forms;

namespace QuanLyTienDienXa.GUI
{
    public partial class FormMain : Form
    {
      
        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {


            btnTongQuan.IconChar = IconChar.ChartBar;
            btnKhachHang.IconChar = IconChar.Users;
            btnHopDong.IconChar = IconChar.FileContract;
            btnCongTo.IconChar = IconChar.Bolt;
            btnChiSo.IconChar = IconChar.Clipboard;
            btnBangGia.IconChar = IconChar.Tags;
            btnHoaDon.IconChar = IconChar.FileInvoiceDollar;
            btnThanhToan.IconChar = IconChar.MoneyCheck;
            btnNhanVien.IconChar = IconChar.UserTie;
            btnThongKe.IconChar = IconChar.ChartLine;

            StyleButton(btnTongQuan);
            StyleButton(btnKhachHang);
            StyleButton(btnHopDong);
            StyleButton(btnCongTo);
            StyleButton(btnChiSo);
            StyleButton(btnBangGia);
            StyleButton(btnHoaDon);
            StyleButton(btnThanhToan);
            StyleButton(btnNhanVien);
            StyleButton(btnThongKe);

            this.Text = "Quản lý tiền điện xã";

            lblNguoiDung.Text = "Người dùng: " + CurrentUser.HoTen;
            lblVaiTro.Text = "Vai trò: " + CurrentUser.VaiTro;

            PhanQuyen();

            // ✅ Mặc định chọn Tổng quan
            DoiMauMenu(btnTongQuan);
            OpenChildForm(new FormTongQuan(), btnTongQuan, "Tổng quan");


        }


        private void PhanQuyen()
        {
            if (CurrentUser.VaiTro == "NHAN_VIEN")
            {
                btnNhanVien.Visible = false;
                btnBangGia.Visible = false;
                
            }
        }

        

        private void OpenChildForm(Form childForm, IconButton btn, string title)
        {

            if (pnlContent.Controls.Count > 0)
                pnlContent.Controls.RemoveAt(0);

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;

            childForm.Show();

        }

        private void DoiMauMenu(IconButton btnDangChon)
        {
            // Reset màu tất cả button
            ResetButton(btnTongQuan);
            ResetButton(btnKhachHang);
            ResetButton(btnHopDong);
            ResetButton(btnCongTo);
            ResetButton(btnChiSo);
            ResetButton(btnBangGia);
            ResetButton(btnHoaDon);
            ResetButton(btnThanhToan);
            ResetButton(btnNhanVien);
            ResetButton(btnThongKe);

            // Active button
            btnDangChon.BackColor = Color.FromArgb(0, 119, 182);
            btnDangChon.ForeColor = Color.FromArgb(255, 200, 87);
            btnDangChon.IconColor = Color.FromArgb(255, 200, 87);
        }
        private void ResetButton(IconButton btn)
        {
            btn.BackColor = Color.FromArgb(11, 31, 58);
            btn.ForeColor = Color.White;
            btn.IconColor = Color.White;
        }
        private void StyleButton(IconButton btn)
        {
            btn.BackColor = Color.FromArgb(11, 31, 58);
            btn.ForeColor = Color.White;
            btn.IconColor = Color.White;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.TextImageRelation = TextImageRelation.ImageBeforeText;

            btn.Padding = new Padding(10, 0, 0, 0);
            
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
               "Bạn có chắc chắn muốn đăng xuất?",
               "Xác nhận",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Question
           );

            if (result == DialogResult.Yes)
            {
                CurrentUser.Clear();

                FormDangNhap frm = new FormDangNhap();
                frm.Show();

                this.Close();
            }
        }

        
        private void btnTongQuan_Click_1(object sender, EventArgs e)
        {
            DoiMauMenu(btnTongQuan);
            lblTieuDeTrang.Text = "Tổng quan";
            OpenChildForm(new FormTongQuan(), btnTongQuan, "Tổng quan");

        }

        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            lblTieuDeTrang.Text = "Khách hàng";
            DoiMauMenu(btnKhachHang);
            OpenChildForm(new FormKhachHang(), btnKhachHang, "Quản lý khách hàng");

        }

        private void btnCongTo_Click_1(object sender, EventArgs e)
        {
            lblTieuDeTrang.Text = "Công tơ điện";
            DoiMauMenu(btnCongTo);
            OpenChildForm(new FormCongTo(), btnCongTo, "Quản lý công tơ điện");

        }

        private void btnChiSo_Click(object sender, EventArgs e)
        {
            lblTieuDeTrang.Text = "Chỉ số điện";
            DoiMauMenu(btnChiSo);
            OpenChildForm(new FormChiSo(), btnChiSo, "Quản lý chỉ số điện");

        }

        private void btnHopDong_Click_1(object sender, EventArgs e)
        {
            lblTieuDeTrang.Text = "Quản lý hợp đồng điện";
            DoiMauMenu(btnHopDong);

            OpenChildForm(new FormHopDong(), btnHopDong, "Quản lý hợp đồng điện");

        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            lblTieuDeTrang.Text = "Hóa đơn ";
            DoiMauMenu(btnHoaDon);
            OpenChildForm(new FormHoaDon(), btnHoaDon, "Quản lý hóa đơn tiền điện");

        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            lblTieuDeTrang.Text = "Lịch sử thanh toán";
            DoiMauMenu(btnThanhToan);
             OpenChildForm(new FormThanhToan(), btnThanhToan, "Quản lý thanh toán");
        

        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            lblTieuDeTrang.Text = "Thống kê - báo cáo";
            DoiMauMenu(btnThongKe);
            OpenChildForm(new FormThongKe(), btnThongKe, "Báo cáo - thống kê");

        }

        private void btnBangGia_Click(object sender, EventArgs e)
        {
            lblTieuDeTrang.Text = "Bảng giá điện";
            DoiMauMenu(btnBangGia);
            OpenChildForm(new FormBangGia(), btnBangGia, "Quản lý bảng giá điện");

        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            lblTieuDeTrang.Text = "Quản lý nhân viên";
            DoiMauMenu(btnNhanVien);
            OpenChildForm(new FormNhanVien(), btnNhanVien, "Quản lý nhân viên");

        }
    }
}

