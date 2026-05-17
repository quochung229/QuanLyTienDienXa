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
    public class NhanVienDAL
    {


        public DataTable DangNhap(string tenDangNhap, string matKhau)
        {
            string sql = @"
                SELECT 
                    MaNV,
                    TenDangNhap,
                    MatKhau,
                    HoTen,
                    NgayTao,
                    SDT,
                    Email,
                    VaiTro,
                    TrangThai
                FROM NhanVien
                WHERE TenDangNhap = @TenDangNhap
                  AND MatKhau = @MatKhau
                  AND TrangThai = 1";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", matKhau)
            };

            return DatabaseHelper.ExecuteQuery(sql, parameters);
        }

        public DataTable LayDanhSachNhanVien()
        {
            string sql = @"
                SELECT 
                    MaNV,
                    TenDangNhap,
                    HoTen,
                    NgayTao,
                    SDT,
                    Email,
                    VaiTro,
                    TrangThai
                FROM NhanVien";

            return DatabaseHelper.ExecuteQuery(sql);
        }

        public bool KiemTraTenDangNhapTonTai(string tenDangNhap)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM NhanVien
                WHERE TenDangNhap = @TenDangNhap";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TenDangNhap", tenDangNhap)
            };

            int count = (int)DatabaseHelper.ExecuteScalar(sql, parameters);

            return count > 0;
        }

        public int ThemNhanVien(NhanVienDTO nv)
        {
            string sql = @"
                INSERT INTO NhanVien
                (
                    MaNV,
                    TenDangNhap,
                    MatKhau,
                    HoTen,
                    SDT,
                    Email,
                    VaiTro,
                    TrangThai
                )
                VALUES
                (
                    @MaNV,
                    @TenDangNhap,
                    @MatKhau,
                    @HoTen,
                    @SDT,
                    @Email,
                    @VaiTro,
                    @TrangThai
                )";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaNV", nv.MaNV),
                new SqlParameter("@TenDangNhap", nv.TenDangNhap),
                new SqlParameter("@MatKhau", nv.MatKhau),
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@SDT", nv.SDT ?? ""),
                new SqlParameter("@Email", nv.Email ?? ""),
                new SqlParameter("@VaiTro", nv.VaiTro),
                new SqlParameter("@TrangThai", nv.TrangThai)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, parameters);
        }

        public int CapNhatNhanVien(NhanVienDTO nv)
        {
            string sql = @"
                UPDATE NhanVien
                SET 
                    HoTen = @HoTen,
                    SDT = @SDT,
                    Email = @Email,
                    VaiTro = @VaiTro,
                    TrangThai = @TrangThai
                WHERE MaNV = @MaNV";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaNV", nv.MaNV),
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@SDT", nv.SDT ?? ""),
                new SqlParameter("@Email", nv.Email ?? ""),
                new SqlParameter("@VaiTro", nv.VaiTro),
                new SqlParameter("@TrangThai", nv.TrangThai)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, parameters);
        }

        public int DoiMatKhau(string maNV, string matKhauMoi)
        {
            string sql = @"
                UPDATE NhanVien
                SET MatKhau = @MatKhauMoi
                WHERE MaNV = @MaNV";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaNV", maNV),
                new SqlParameter("@MatKhauMoi", matKhauMoi)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, parameters);
        }

        public int KhoaTaiKhoan(string maNV)
        {
            string sql = @"
                UPDATE NhanVien
                SET TrangThai = 0
                WHERE MaNV = @MaNV";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaNV", maNV)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, parameters);
        }

        public int MoKhoaTaiKhoan(string maNV)
        {
            string sql = @"
                UPDATE NhanVien
                SET TrangThai = 1
                WHERE MaNV = @MaNV";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaNV", maNV)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, parameters);
        }
        public DataTable GetAll()
        {
            string sql = @"
                SELECT 
                    MaNV,
                    TenDangNhap,
                    HoTen,
                    NgayTao,
                    SDT,
                    Email,
                    VaiTro,
                    TrangThai
                FROM NhanVien
                ORDER BY NgayTao DESC";

            return DatabaseHelper.ExecuteQuery(sql);
        }

        public DataTable Search(string keyword)
        {
            string sql = @"
                SELECT 
                    MaNV,
                    TenDangNhap,
                    HoTen,
                    NgayTao,
                    SDT,
                    Email,
                    VaiTro,
                    TrangThai
                FROM NhanVien
                WHERE MaNV LIKE @kw
                   OR TenDangNhap LIKE @kw
                   OR HoTen LIKE @kw
                   OR SDT LIKE @kw
                   OR Email LIKE @kw
                   OR VaiTro LIKE @kw
                ORDER BY NgayTao DESC";

            SqlParameter[] p =
            {
                new SqlParameter("@kw", "%" + keyword + "%")
            };

            return DatabaseHelper.ExecuteQuery(sql, p);
        }

        public bool ExistsMaNV(string maNV)
        {
            string sql = @"
                SELECT COUNT(*) 
                FROM NhanVien 
                WHERE MaNV = @MaNV";

            SqlParameter[] p =
            {
                new SqlParameter("@MaNV", maNV)
            };

            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p)) > 0;
        }

        public bool ExistsTenDangNhap(string tenDangNhap)
        {
            string sql = @"
                SELECT COUNT(*) 
                FROM NhanVien 
                WHERE TenDangNhap = @TenDangNhap";

            SqlParameter[] p =
            {
                new SqlParameter("@TenDangNhap", tenDangNhap)
            };

            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p)) > 0;
        }

        public bool ExistsTenDangNhapKhacMaNV(string tenDangNhap, string maNV)
        {
            string sql = @"
                SELECT COUNT(*) 
                FROM NhanVien 
                WHERE TenDangNhap = @TenDangNhap
                  AND MaNV <> @MaNV";

            SqlParameter[] p =
            {
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MaNV", maNV)
            };

            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p)) > 0;
        }

        public int Insert(NhanVienDTO nv)
        {
            string sql = @"
                INSERT INTO NhanVien
                (
                    MaNV,
                    TenDangNhap,
                    MatKhau,
                    HoTen,
                    SDT,
                    Email,
                    VaiTro,
                    TrangThai
                )
                VALUES
                (
                    @MaNV,
                    @TenDangNhap,
                    @MatKhau,
                    @HoTen,
                    @SDT,
                    @Email,
                    @VaiTro,
                    @TrangThai
                )";

            SqlParameter[] p =
            {
                new SqlParameter("@MaNV", nv.MaNV),
                new SqlParameter("@TenDangNhap", nv.TenDangNhap),
                new SqlParameter("@MatKhau", nv.MatKhau),
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@SDT", string.IsNullOrWhiteSpace(nv.SDT) ? (object)DBNull.Value : nv.SDT),
                new SqlParameter("@Email", string.IsNullOrWhiteSpace(nv.Email) ? (object)DBNull.Value : nv.Email),
                new SqlParameter("@VaiTro", nv.VaiTro),
                new SqlParameter("@TrangThai", nv.TrangThai)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }

        public int Update(NhanVienDTO nv)
        {
            string sql = @"
                UPDATE NhanVien
                SET
                    TenDangNhap = @TenDangNhap,
                    HoTen = @HoTen,
                    SDT = @SDT,
                    Email = @Email,
                    VaiTro = @VaiTro,
                    TrangThai = @TrangThai
                WHERE MaNV = @MaNV";

            SqlParameter[] p =
            {
                new SqlParameter("@MaNV", nv.MaNV),
                new SqlParameter("@TenDangNhap", nv.TenDangNhap),
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@SDT", string.IsNullOrWhiteSpace(nv.SDT) ? (object)DBNull.Value : nv.SDT),
                new SqlParameter("@Email", string.IsNullOrWhiteSpace(nv.Email) ? (object)DBNull.Value : nv.Email),
                new SqlParameter("@VaiTro", nv.VaiTro),
                new SqlParameter("@TrangThai", nv.TrangThai)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }

        public int UpdateMatKhau(string maNV, string matKhauMoi)
        {
            string sql = @"
                UPDATE NhanVien
                SET MatKhau = @MatKhau
                WHERE MaNV = @MaNV";

            SqlParameter[] p =
            {
                new SqlParameter("@MaNV", maNV),
                new SqlParameter("@MatKhau", matKhauMoi)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }

        public int UpdateTrangThai(string maNV, bool trangThai)
        {
            string sql = @"
                UPDATE NhanVien
                SET TrangThai = @TrangThai
                WHERE MaNV = @MaNV";

            SqlParameter[] p =
            {
                new SqlParameter("@MaNV", maNV),
                new SqlParameter("@TrangThai", trangThai)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }



    }
}
