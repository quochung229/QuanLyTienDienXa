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
    public class BangGiaDAL
    {

        public DataTable GetAllBangGia()
        {
            string sql = @"
                SELECT 
                    MaBangGia,
                    TenBangGia,
                    MucDichSD,
                    KieuTinhGia,
                    NgayApDung,
                    NgayKetThuc,
                    TrangThai
                FROM BangGiaDien
                ORDER BY NgayApDung DESC";

            return DatabaseHelper.ExecuteQuery(sql);
        }

        public DataTable SearchBangGia(string keyword)
        {
            string sql = @"
                SELECT 
                    MaBangGia,
                    TenBangGia,
                    MucDichSD,
                    KieuTinhGia,
                    NgayApDung,
                    NgayKetThuc,
                    TrangThai
                FROM BangGiaDien
                WHERE MaBangGia LIKE @kw
                   OR TenBangGia LIKE @kw
                   OR MucDichSD LIKE @kw
                   OR KieuTinhGia LIKE @kw
                ORDER BY NgayApDung DESC";

            SqlParameter[] p =
            {
                new SqlParameter("@kw", "%" + keyword + "%")
            };

            return DatabaseHelper.ExecuteQuery(sql, p);
        }

        public bool ExistsBangGia(string maBangGia)
        {
            string sql = @"
                SELECT COUNT(*) 
                FROM BangGiaDien 
                WHERE MaBangGia = @MaBangGia";

            SqlParameter[] p =
            {
                new SqlParameter("@MaBangGia", maBangGia)
            };

            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p)) > 0;
        }

        public DataTable GetBangGiaByMa(string maBangGia)
        {
            string sql = @"
                SELECT *
                FROM BangGiaDien
                WHERE MaBangGia = @MaBangGia";

            SqlParameter[] p =
            {
                new SqlParameter("@MaBangGia", maBangGia)
            };

            return DatabaseHelper.ExecuteQuery(sql, p);
        }

        public int InsertBangGia(BangGiaDTO bg)
        {
            string sql = @"
                INSERT INTO BangGiaDien
                (
                    MaBangGia,
                    TenBangGia,
                    MucDichSD,
                    KieuTinhGia,
                    NgayApDung,
                    NgayKetThuc,
                    TrangThai
                )
                VALUES
                (
                    @MaBangGia,
                    @TenBangGia,
                    @MucDichSD,
                    @KieuTinhGia,
                    @NgayApDung,
                    @NgayKetThuc,
                    @TrangThai
                )";

            SqlParameter[] p =
            {
                new SqlParameter("@MaBangGia", bg.MaBangGia),
                new SqlParameter("@TenBangGia", bg.TenBangGia),
                new SqlParameter("@MucDichSD", bg.MucDichSD),
                new SqlParameter("@KieuTinhGia", bg.KieuTinhGia),
                new SqlParameter("@NgayApDung", bg.NgayApDung),
                new SqlParameter("@NgayKetThuc", bg.NgayKetThuc.HasValue ? (object)bg.NgayKetThuc.Value : DBNull.Value),
                new SqlParameter("@TrangThai", bg.TrangThai)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }

        public int UpdateBangGia(BangGiaDTO bg)
        {
            string sql = @"
                UPDATE BangGiaDien
                SET
                    TenBangGia = @TenBangGia,
                    MucDichSD = @MucDichSD,
                    KieuTinhGia = @KieuTinhGia,
                    NgayApDung = @NgayApDung,
                    NgayKetThuc = @NgayKetThuc,
                    TrangThai = @TrangThai
                WHERE MaBangGia = @MaBangGia";

            SqlParameter[] p =
            {
                new SqlParameter("@MaBangGia", bg.MaBangGia),
                new SqlParameter("@TenBangGia", bg.TenBangGia),
                new SqlParameter("@MucDichSD", bg.MucDichSD),
                new SqlParameter("@KieuTinhGia", bg.KieuTinhGia),
                new SqlParameter("@NgayApDung", bg.NgayApDung),
                new SqlParameter("@NgayKetThuc", bg.NgayKetThuc.HasValue ? (object)bg.NgayKetThuc.Value : DBNull.Value),
                new SqlParameter("@TrangThai", bg.TrangThai)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }

        public int NgungBangGia(string maBangGia)
        {
            string sql = @"
                UPDATE BangGiaDien
                SET 
                    TrangThai = 0,
                    NgayKetThuc = ISNULL(NgayKetThuc, GETDATE())
                WHERE MaBangGia = @MaBangGia";

            SqlParameter[] p =
            {
                new SqlParameter("@MaBangGia", maBangGia)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }

        public DataTable GetBacGiaByMaBangGia(string maBangGia)
        {
            string sql = @"
                SELECT
                    MaBacGia,
                    MaBangGia,
                    Bac,
                    TuKWh,
                    DenKWh,
                    CapDienAp,
                    KhungGio,
                    DonGia,
                    TrangThai
                FROM BacGiaDien
                WHERE MaBangGia = @MaBangGia
                ORDER BY ISNULL(Bac, 999), ISNULL(TuKWh, 999999), KhungGio";

            SqlParameter[] p =
            {
                new SqlParameter("@MaBangGia", maBangGia)
            };

            return DatabaseHelper.ExecuteQuery(sql, p);
        }

        public bool ExistsBacGia(string maBacGia)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM BacGiaDien
                WHERE MaBacGia = @MaBacGia";

            SqlParameter[] p =
            {
                new SqlParameter("@MaBacGia", maBacGia)
            };

            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p)) > 0;
        }

        public bool BacGiaDaDungTrongHoaDon(string maBacGia)
        {
            string sql = @"
                SELECT COUNT(*)
                FROM CT_HoaDon
                WHERE MaBacGia = @MaBacGia";

            SqlParameter[] p =
            {
                new SqlParameter("@MaBacGia", maBacGia)
            };

            return Convert.ToInt32(DatabaseHelper.ExecuteScalar(sql, p)) > 0;
        }

        public DataTable GetBacGiaDangHoatDongCungBangGia(string maBangGia)
        {
            string sql = @"
                SELECT *
                FROM BacGiaDien
                WHERE MaBangGia = @MaBangGia
                  AND TrangThai = 1";

            SqlParameter[] p =
            {
                new SqlParameter("@MaBangGia", maBangGia)
            };

            return DatabaseHelper.ExecuteQuery(sql, p);
        }

        public int InsertBacGia(BacGiaDienDTO bg)
        {
            string sql = @"
                INSERT INTO BacGiaDien
                (
                    MaBacGia,
                    MaBangGia,
                    Bac,
                    TuKWh,
                    DenKWh,
                    CapDienAp,
                    KhungGio,
                    DonGia,
                    TrangThai
                )
                VALUES
                (
                    @MaBacGia,
                    @MaBangGia,
                    @Bac,
                    @TuKWh,
                    @DenKWh,
                    @CapDienAp,
                    @KhungGio,
                    @DonGia,
                    @TrangThai
                )";

            SqlParameter[] p =
            {
                new SqlParameter("@MaBacGia", bg.MaBacGia),
                new SqlParameter("@MaBangGia", bg.MaBangGia),
                new SqlParameter("@Bac", bg.Bac.HasValue ? (object)bg.Bac.Value : DBNull.Value),
                new SqlParameter("@TuKWh", bg.TuKWh.HasValue ? (object)bg.TuKWh.Value : DBNull.Value),
                new SqlParameter("@DenKWh", bg.DenKWh.HasValue ? (object)bg.DenKWh.Value : DBNull.Value),
                new SqlParameter("@CapDienAp", string.IsNullOrWhiteSpace(bg.CapDienAp) ? (object)DBNull.Value : bg.CapDienAp),
                new SqlParameter("@KhungGio", string.IsNullOrWhiteSpace(bg.KhungGio) ? (object)DBNull.Value : bg.KhungGio),
                new SqlParameter("@DonGia", bg.DonGia),
                new SqlParameter("@TrangThai", bg.TrangThai)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }

        public int UpdateBacGia(BacGiaDienDTO bg)
        {
            string sql = @"
                UPDATE BacGiaDien
                SET
                    Bac = @Bac,
                    TuKWh = @TuKWh,
                    DenKWh = @DenKWh,
                    CapDienAp = @CapDienAp,
                    KhungGio = @KhungGio,
                    DonGia = @DonGia,
                    TrangThai = @TrangThai
                WHERE MaBacGia = @MaBacGia";

            SqlParameter[] p =
            {
                new SqlParameter("@MaBacGia", bg.MaBacGia),
                new SqlParameter("@Bac", bg.Bac.HasValue ? (object)bg.Bac.Value : DBNull.Value),
                new SqlParameter("@TuKWh", bg.TuKWh.HasValue ? (object)bg.TuKWh.Value : DBNull.Value),
                new SqlParameter("@DenKWh", bg.DenKWh.HasValue ? (object)bg.DenKWh.Value : DBNull.Value),
                new SqlParameter("@CapDienAp", string.IsNullOrWhiteSpace(bg.CapDienAp) ? (object)DBNull.Value : bg.CapDienAp),
                new SqlParameter("@KhungGio", string.IsNullOrWhiteSpace(bg.KhungGio) ? (object)DBNull.Value : bg.KhungGio),
                new SqlParameter("@DonGia", bg.DonGia),
                new SqlParameter("@TrangThai", bg.TrangThai)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }

        public int NgungBacGia(string maBacGia)
        {
            string sql = @"
                UPDATE BacGiaDien
                SET TrangThai = 0
                WHERE MaBacGia = @MaBacGia";

            SqlParameter[] p =
            {
                new SqlParameter("@MaBacGia", maBacGia)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }


    }
}
