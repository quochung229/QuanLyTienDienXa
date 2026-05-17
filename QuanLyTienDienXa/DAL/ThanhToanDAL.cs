using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.DAL
{
    public class ThanhToanDAL
    {
        public DataTable GetHoaDonCanThanhToan()
        {
            string sql = @"
                SELECT 
                    MaHoaDon,
                    MaKH,
                    TenChuHo,
                    MaHD,
                    Thang,
                    Nam,
                    SoDienTieuThu,
                    TongTien,
                    NgayLap,
                    HanTT,
                    TrangThaiHienThi
                FROM v_HoaDon
                WHERE TrangThaiHienThi IN (N'Chưa thanh toán', N'Quá hạn')
                ORDER BY Nam DESC, Thang DESC, HanTT ASC";

            return DatabaseHelper.ExecuteQuery(sql);
        }

        public DataTable SearchHoaDonCanThanhToan(string keyword)
        {
            string sql = @"
                SELECT 
                    MaHoaDon,
                    MaKH,
                    TenChuHo,
                    MaHD,
                    Thang,
                    Nam,
                    SoDienTieuThu,
                    TongTien,
                    NgayLap,
                    HanTT,
                    TrangThaiHienThi
                FROM v_HoaDon
                WHERE TrangThaiHienThi IN (N'Chưa thanh toán', N'Quá hạn')
                  AND (
                        MaHoaDon LIKE @kw
                     OR MaKH LIKE @kw
                     OR TenChuHo LIKE @kw
                     OR MaHD LIKE @kw
                  )
                ORDER BY Nam DESC, Thang DESC, HanTT ASC";

            SqlParameter[] p =
            {
                new SqlParameter("@kw", "%" + keyword + "%")
            };

            return DatabaseHelper.ExecuteQuery(sql, p);
        }

        public DataTable GetLichSuThanhToan()
        {
            string sql = @"
                SELECT 
                    tt.MaThanhToan,
                    tt.MaHoaDon,
                    kh.MaKH,
                    kh.TenChuHo,
                    hd.MaHD,
                    tt.MaNV,
                    nv.HoTen AS TenNhanVien,
                    tt.SoTien,
                    tt.NgayTT,
                    tt.HinhThucTT,
                    tt.TrangThai
                FROM ThanhToan tt
                JOIN HoaDon hd ON tt.MaHoaDon = hd.MaHoaDon
                JOIN HopDongDien hdd ON hd.MaHD = hdd.MaHD
                JOIN KhachHang kh ON hdd.MaKH = kh.MaKH
                JOIN NhanVien nv ON tt.MaNV = nv.MaNV
                ORDER BY tt.NgayTT DESC";

            return DatabaseHelper.ExecuteQuery(sql);
        }

        public DataTable SearchLichSuThanhToan(string keyword)
        {
            string sql = @"
                SELECT 
                    tt.MaThanhToan,
                    tt.MaHoaDon,
                    kh.MaKH,
                    kh.TenChuHo,
                    hd.MaHD,
                    tt.MaNV,
                    nv.HoTen AS TenNhanVien,
                    tt.SoTien,
                    tt.NgayTT,
                    tt.HinhThucTT,
                    tt.TrangThai
                FROM ThanhToan tt
                JOIN HoaDon hd ON tt.MaHoaDon = hd.MaHoaDon
                JOIN HopDongDien hdd ON hd.MaHD = hdd.MaHD
                JOIN KhachHang kh ON hdd.MaKH = kh.MaKH
                JOIN NhanVien nv ON tt.MaNV = nv.MaNV
                WHERE tt.MaHoaDon LIKE @kw
                   OR kh.MaKH LIKE @kw
                   OR kh.TenChuHo LIKE @kw
                   OR hd.MaHD LIKE @kw
                   OR nv.HoTen LIKE @kw
                   OR tt.HinhThucTT LIKE @kw
                ORDER BY tt.NgayTT DESC";

            SqlParameter[] p =
            {
                new SqlParameter("@kw", "%" + keyword + "%")
            };

            return DatabaseHelper.ExecuteQuery(sql, p);
        }

    }
}
