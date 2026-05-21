using QuanLyTienDienXa.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.DAL
{
    public class HopDongDienDAL
    {
        public DataTable GetAll()
        {
            string sql = @"
                SELECT 
                    hd.MaHD,
                    hd.MaKH,
                    kh.TenChuHo,
                    hd.NgayKy,
                    hd.NgayBatDau,
                    hd.NgayKetThuc,
                    hd.DiaDiem,
                    hd.MucDichSD,
                    hd.CapDienAp,
                    hd.SoHoDungChung,
                    hd.HinhThucTT,
                    hd.TrangThai,
                    hd.MaSoThue
                FROM HopDongDien hd
                JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                ORDER BY hd.NgayKy DESC";

            return DatabaseHelper.ExecuteQuery(sql);
        }
        public bool KhachHangCoHopDongHieuLuc(string maKH)
        {
                string sql = @"
            SELECT COUNT(*)
            FROM HopDongDien
            WHERE MaKH = @MaKH
              AND TrangThai = 'DANG_HIEU_LUC'";

                SqlParameter[] p =
                {
            new SqlParameter("@MaKH", maKH)
        };

            int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p));
            return count > 0;
        }
        public bool KhachHangCoHopDongHieuLucKhac(string maKH, string maHD)
        {
            string sql = @"
            SELECT COUNT(*)
            FROM HopDongDien
            WHERE MaKH = @MaKH
              AND MaHD <> @MaHD
              AND TrangThai = 'DANG_HIEU_LUC'";

                SqlParameter[] p =
                {
            new SqlParameter("@MaKH", maKH),
            new SqlParameter("@MaHD", maHD)
        };

            int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p));
            return count > 0;
        }
        public DataTable Search(string keyword)
        {
            string sql = @"
                SELECT 
                    hd.MaHD,
                    hd.MaKH,
                    kh.TenChuHo,
                    hd.NgayKy,
                    hd.NgayBatDau,
                    hd.NgayKetThuc,
                    hd.DiaDiem,
                    hd.MucDichSD,
                    hd.CapDienAp,
                    hd.SoHoDungChung,
                    hd.HinhThucTT,
                    hd.TrangThai,
                    hd.MaSoThue
                FROM HopDongDien hd
                JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                WHERE hd.MaHD LIKE @kw
                   OR hd.MaKH LIKE @kw
                   OR kh.TenChuHo LIKE @kw
                   OR hd.DiaDiem LIKE @kw
                   OR hd.MucDichSD LIKE @kw
                   OR hd.TrangThai LIKE @kw
                ORDER BY hd.NgayKy DESC";

            SqlParameter[] p =
            {
                new SqlParameter("@kw", "%" + keyword + "%")
            };

            return DatabaseHelper.ExecuteQuery(sql, p);
        }

        public DataTable GetKhachHangDangSuDung()
        {
            string sql = @"
                SELECT 
                    MaKH,
                    MaKH + ' - ' + TenChuHo AS HienThi
                FROM KhachHang
                WHERE TrangThai = 'DANG_SU_DUNG'
                ORDER BY MaKH";

            return DatabaseHelper.ExecuteQuery(sql);
        }

        public bool IsExistsMaHD(string maHD)
        {
            string sql = "SELECT COUNT(*) FROM HopDongDien WHERE MaHD = @MaHD";

            SqlParameter[] p =
            {
                new SqlParameter("@MaHD", maHD)
            };

            int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p));
            return count > 0;
        }

        public bool KhachHangTonTai(string maKH)
        {
            string sql = "SELECT COUNT(*) FROM KhachHang WHERE MaKH = @MaKH";

            SqlParameter[] p =
            {
                new SqlParameter("@MaKH", maKH)
            };

            int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p));
            return count > 0;
        }

        public int Insert(HopDongDienDTO hd)
        {
            string sql = @"
                INSERT INTO HopDongDien
                (
                    MaHD,
                    MaKH,
                    NgayKy,
                    NgayBatDau,
                    NgayKetThuc,
                    DiaDiem,
                    MucDichSD,
                    CapDienAp,
                    SoHoDungChung,
                    HinhThucTT,
                    TrangThai,
                    MaSoThue
                )
                VALUES
                (
                    @MaHD,
                    @MaKH,
                    @NgayKy,
                    @NgayBatDau,
                    @NgayKetThuc,
                    @DiaDiem,
                    @MucDichSD,
                    @CapDienAp,
                    @SoHoDungChung,
                    @HinhThucTT,
                    @TrangThai,
                    @MaSoThue
                )";

            SqlParameter[] p =
            {
                new SqlParameter("@MaHD", hd.MaHD),
                new SqlParameter("@MaKH", hd.MaKH),
                new SqlParameter("@NgayKy", hd.NgayKy),
                new SqlParameter("@NgayBatDau", hd.NgayBatDau),
                new SqlParameter("@NgayKetThuc", hd.NgayKetThuc.HasValue ? (object)hd.NgayKetThuc.Value : DBNull.Value),
                new SqlParameter("@DiaDiem", string.IsNullOrWhiteSpace(hd.DiaDiem) ? (object)DBNull.Value : hd.DiaDiem),
                new SqlParameter("@MucDichSD", hd.MucDichSD),
                new SqlParameter("@CapDienAp", hd.CapDienAp),
                new SqlParameter("@SoHoDungChung", hd.SoHoDungChung),
                new SqlParameter("@HinhThucTT", hd.HinhThucTT),
                new SqlParameter("@TrangThai", hd.TrangThai),
                new SqlParameter("@MaSoThue", string.IsNullOrWhiteSpace(hd.MaSoThue) ? (object)DBNull.Value : hd.MaSoThue)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }

        public int Update(HopDongDienDTO hd)
        {
            string sql = @"
                UPDATE HopDongDien
                SET 
                    MaKH = @MaKH,
                    NgayKy = @NgayKy,
                    NgayBatDau = @NgayBatDau,
                    NgayKetThuc = @NgayKetThuc,
                    DiaDiem = @DiaDiem,
                    MucDichSD = @MucDichSD,
                    CapDienAp = @CapDienAp,
                    SoHoDungChung = @SoHoDungChung,
                    HinhThucTT = @HinhThucTT,
                    TrangThai = @TrangThai,
                    MaSoThue = @MaSoThue
                WHERE MaHD = @MaHD";

            SqlParameter[] p =
            {
                new SqlParameter("@MaHD", hd.MaHD),
                new SqlParameter("@MaKH", hd.MaKH),
                new SqlParameter("@NgayKy", hd.NgayKy),
                new SqlParameter("@NgayBatDau", hd.NgayBatDau),
                new SqlParameter("@NgayKetThuc", hd.NgayKetThuc.HasValue ? (object)hd.NgayKetThuc.Value : DBNull.Value),
                new SqlParameter("@DiaDiem", string.IsNullOrWhiteSpace(hd.DiaDiem) ? (object)DBNull.Value : hd.DiaDiem),
                new SqlParameter("@MucDichSD", hd.MucDichSD),
                new SqlParameter("@CapDienAp", hd.CapDienAp),
                new SqlParameter("@SoHoDungChung", hd.SoHoDungChung),
                new SqlParameter("@HinhThucTT", hd.HinhThucTT),
                new SqlParameter("@TrangThai", hd.TrangThai),
                new SqlParameter("@MaSoThue", string.IsNullOrWhiteSpace(hd.MaSoThue) ? (object)DBNull.Value : hd.MaSoThue)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }

        public int UpdateTrangThai(string maHD, string trangThai, DateTime? ngayKetThuc)
        {
            string sql = @"
                UPDATE HopDongDien
                SET 
                    TrangThai = @TrangThai,
                    NgayKetThuc = @NgayKetThuc
                WHERE MaHD = @MaHD";

            SqlParameter[] p =
            {
                new SqlParameter("@MaHD", maHD),
                new SqlParameter("@TrangThai", trangThai),
                new SqlParameter("@NgayKetThuc", ngayKetThuc.HasValue ? (object)ngayKetThuc.Value : DBNull.Value)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }

        public bool CoHoaDonChuaThanhToan(string maHD)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM HoaDon
                WHERE MaHD = @MaHD
                  AND TrangThai IN ('CHUA_THANH_TOAN', 'QUA_HAN')";

            SqlParameter[] p =
            {
                new SqlParameter("@MaHD", maHD)
            };

            int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p));
            return count > 0;
        }

        public bool CoCongTo(string maHD)
        {
            string sql = "SELECT COUNT(*) FROM CongToDien WHERE MaHD = @MaHD";

            SqlParameter[] p =
            {
                new SqlParameter("@MaHD", maHD)
            };

            int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p));
            return count > 0;
        }

    }
}
