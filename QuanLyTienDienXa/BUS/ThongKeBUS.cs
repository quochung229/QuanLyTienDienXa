using QuanLyTienDienXa.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.BUS
{
    public class ThongKeBUS
    {
        private ThongKeDAL dal = new ThongKeDAL();

        public int TongKhachHang() => dal.TongKhachHang();
        public int TongHopDong() => dal.TongHopDongHieuLuc();
        public int HoaDonChuaTT() => dal.HoaDonChuaThanhToan();
        public int HoaDonQuaHan() => dal.HoaDonQuaHan();

        public decimal DoanhThu(int thang, int nam)
            => dal.DoanhThuThang(thang, nam);

        public int SanLuong(int thang, int nam)
            => dal.SanLuongThang(thang, nam);

        public DataTable DoanhThuChart(int nam)
            => dal.DoanhThu12Thang(nam);

        public DataTable SanLuongChart(int nam)
            => dal.SanLuong12Thang(nam);

        public DataTable TrangThaiChart(int nam)
            => dal.TrangThaiHoaDon(nam);

        public DataTable HoaDonCanChuY()
            => dal.HoaDonCanChuY();

    }
}
