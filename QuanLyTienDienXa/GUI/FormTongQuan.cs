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
    public partial class FormTongQuan : Form
    {
        public FormTongQuan()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormTongQuan_Load(object sender, EventArgs e)
        {
            LoadThongKe();
            LoadHoaDonChuaTT();
        }

        private void LoadThongKe()
        {
            // Tổng khách hàng
            string sql1 = "SELECT COUNT(*) FROM KhachHang WHERE TrangThai='DANG_SU_DUNG'";
            lblTongKH.Text = DatabaseHelper.ExecuteScalar(sql1).ToString();

            // Hợp đồng
            string sql2 = "SELECT COUNT(*) FROM HopDongDien WHERE TrangThai='DANG_HIEU_LUC'";
            lblHopDong.Text = DatabaseHelper.ExecuteScalar(sql2).ToString();

            // Hóa đơn chưa thanh toán
            string sql3 = "SELECT COUNT(*) FROM HoaDon WHERE TrangThai='CHUA_THANH_TOAN'";
            lblChuaThanhToan.Text = DatabaseHelper.ExecuteScalar(sql3).ToString();

            // Doanh thu tháng
            string sql4 = @"
                SELECT ISNULL(SUM(TongTien),0)
                FROM HoaDon
                WHERE MONTH(NgayLap) = MONTH(GETDATE())
                AND YEAR(NgayLap) = YEAR(GETDATE())
                AND TrangThai='DA_THANH_TOAN'";

            lblDoanhThu.Text = Convert.ToDecimal(
                DatabaseHelper.ExecuteScalar(sql4)
            ).ToString("N0") + " VNĐ";
        }

        private void LoadHoaDonChuaTT()
        {
            string sql = @"
                SELECT MaHoaDon, MaHD, TongTien, HanTT
                FROM HoaDon
                WHERE TrangThai='CHUA_THANH_TOAN'
                ORDER BY HanTT ASC";

            dgvHoaDon.DataSource = DatabaseHelper.ExecuteQuery(sql);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pnlCard1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
