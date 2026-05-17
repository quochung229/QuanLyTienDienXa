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
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyTienDienXa.GUI
{
    public partial class FormThongKe : Form
    {
        private ThongKeBUS bus = new ThongKeBUS();
        public FormThongKe()
        {
            InitializeComponent();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void FormThongKe_Load(object sender, EventArgs e)
        {
            LoadCombo();
            LoadThongKe();
        }
        private void LoadCombo()
        {
            cboThang.Items.Clear();
            for (int i = 1; i <= 12; i++)
                cboThang.Items.Add(i);

            cboNam.Items.Clear();
            int year = DateTime.Now.Year;

            for (int i = year - 5; i <= year; i++)
                cboNam.Items.Add(i);

            cboThang.SelectedItem = DateTime.Now.Month;
            cboNam.SelectedItem = year;
        }

        private void LoadThongKe()
        {
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);

            // CARD
            lblTongKhachHang.Text = bus.TongKhachHang().ToString();
            lblHopDongHieuLuc.Text = bus.TongHopDong().ToString();
            lblHoaDonChuaTT.Text = bus.HoaDonChuaTT().ToString();
            lblHoaDonQuaHan.Text = bus.HoaDonQuaHan().ToString();

            lblDoanhThuThang.Text = bus.DoanhThu(thang, nam).ToString("N0") + " VNĐ";
            lblSanLuongThang.Text = bus.SanLuong(thang, nam).ToString("N0") + " kWh";

            // CHART
            LoadChartDoanhThu(nam);
            LoadChartSanLuong(nam);
            LoadChartTrangThai(nam);

            // GRID
            dgvHoaDonCanChuY.DataSource = bus.HoaDonCanChuY();
        }

        private void LoadChartDoanhThu(int nam)
        {
            DataTable dt = bus.DoanhThuChart(nam);

            chartDoanhThu.Series.Clear();
            Series s = new Series("Doanh thu");
            s.ChartType = SeriesChartType.Column;

            foreach (DataRow r in dt.Rows)
            {
                s.Points.AddXY("T" + r["Thang"], r["DoanhThu"]);
            }

            chartDoanhThu.Series.Add(s);
        }

        private void LoadChartSanLuong(int nam)
        {
            DataTable dt = bus.SanLuongChart(nam);

            chartSanLuong.Series.Clear();
            Series s = new Series("Sản lượng");
            s.ChartType = SeriesChartType.Line;

            foreach (DataRow r in dt.Rows)
            {
                s.Points.AddXY("T" + r["Thang"], r["SanLuong"]);
            }

            chartSanLuong.Series.Add(s);
        }

        private void LoadChartTrangThai(int nam)
        {
            DataTable dt = bus.TrangThaiChart(nam);

            chartTrangThaiHoaDon.Series.Clear();
            Series s = new Series("Trạng thái");
            s.ChartType = SeriesChartType.Pie;

            foreach (DataRow r in dt.Rows)
            {
                s.Points.AddXY(r["TrangThaiHienThi"], r["SoLuong"]);
            }

            chartTrangThaiHoaDon.Series.Add(s);
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            LoadThongKe();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadCombo();
            LoadThongKe();

        }
    }
}
