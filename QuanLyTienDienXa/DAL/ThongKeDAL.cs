using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.DAL
{
    public class ThongKeDAL
    {

        public int TongKhachHang()
        {
            string sql = @"
                SELECT COUNT(*) 
                FROM KhachHang
                WHERE TrangThai = 'DANG_SU_DUNG'";

            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql));
        }

        public int TongHopDongHieuLuc()
        {
            string sql = @"
                SELECT COUNT(*) 
                FROM HopDongDien
                WHERE TrangThai = 'DANG_HIEU_LUC'";

            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql));
        }

        public int HoaDonChuaThanhToan()
        {
            string sql = @"
                SELECT COUNT(*) 
                FROM v_HoaDon
                WHERE TrangThaiHienThi = N'Chưa thanh toán'";

            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql));
        }

        public int HoaDonQuaHan()
        {
            string sql = @"
                SELECT COUNT(*) 
                FROM v_HoaDon
                WHERE TrangThaiHienThi = N'Quá hạn'";

            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql));
        }

        // ===========================
        // THỐNG KÊ THEO THÁNG
        // ===========================

        public decimal DoanhThuThang(int thang, int nam)
        {
            string sql = @"
                SELECT ISNULL(SUM(TongTien), 0)
                FROM v_HoaDon
                WHERE Thang = @Thang 
                  AND Nam = @Nam
                  AND TrangThaiHienThi = N'Đã thanh toán'";

            SqlParameter[] p =
            {
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam)
            };

            return Convert.ToDecimal(DatabaseHelper.ExecuteScalar(sql, p));
        }

        public int SanLuongThang(int thang, int nam)
        {
            string sql = @"
                SELECT ISNULL(SUM(SoDienTieuThu), 0)
                FROM v_HoaDon
                WHERE Thang = @Thang 
                  AND Nam = @Nam";

            SqlParameter[] p =
            {
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam)
            };

            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p));
        }

        // ===========================
        // BIỂU ĐỒ 12 THÁNG
        // ===========================

        public DataTable DoanhThu12Thang(int nam)
        {
            string sql = @"
                SELECT 
                    Thang,
                    ISNULL(SUM(TongTien), 0) AS DoanhThu
                FROM v_HoaDon
                WHERE Nam = @Nam
                  AND TrangThaiHienThi = N'Đã thanh toán'
                GROUP BY Thang
                ORDER BY Thang";

            SqlParameter[] p =
            {
                new SqlParameter("@Nam", nam)
            };

            return DatabaseHelper.ExecuteQuery(sql, p);
        }

        public DataTable SanLuong12Thang(int nam)
        {
            string sql = @"
                SELECT 
                    Thang,
                    ISNULL(SUM(SoDienTieuThu), 0) AS SanLuong
                FROM v_HoaDon
                WHERE Nam = @Nam
                GROUP BY Thang
                ORDER BY Thang";

            SqlParameter[] p =
            {
                new SqlParameter("@Nam", nam)
            };

            return DatabaseHelper.ExecuteQuery(sql, p);
        }

        // ===========================
        // BIỂU ĐỒ TRẠNG THÁI
        // ===========================

        public DataTable TrangThaiHoaDon(int nam)
        {
            string sql = @"
                SELECT 
                    TrangThaiHienThi,
                    COUNT(*) AS SoLuong
                FROM v_HoaDon
                WHERE Nam = @Nam
                GROUP BY TrangThaiHienThi";

            SqlParameter[] p =
            {
                new SqlParameter("@Nam", nam)
            };

            return DatabaseHelper.ExecuteQuery(sql, p);
        }

        // ===========================
        // DANH SÁCH CẦN CHÚ Ý
        // ===========================

        public DataTable HoaDonCanChuY()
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
                    HanTT,
                    TrangThaiHienThi
                FROM v_HoaDon
                WHERE TrangThaiHienThi IN 
                      (N'Chưa thanh toán', N'Quá hạn')
                ORDER BY Nam DESC, Thang DESC, HanTT ASC";

            return DatabaseHelper.ExecuteQuery(sql);
        }


    }
}
