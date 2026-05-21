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
    public class KhachHangDAL
    {
        public DataTable GetAll()
        {
            string sql = "SELECT * FROM KhachHang";
            return DatabaseHelper.ExecuteQuery(sql);
        }

        public DataTable Search(string keyword)
        {
            string sql = @"
                SELECT * FROM KhachHang
                WHERE TenChuHo LIKE @kw OR MaKH LIKE @kw";

            SqlParameter[] param =
            {
                new SqlParameter("@kw", "%" + keyword + "%")
            };

            return DatabaseHelper.ExecuteQuery(sql, param);
        }

        public int Insert(KhachHangDTO kh)
        {
                string sql = @"
            INSERT INTO KhachHang
            (MaKH, TenChuHo, DiaChi, SDT, TrangThai, NgayTao)
            VALUES
            (@MaKH, @Ten, @DiaChi, @SDT, 'DANG_SU_DUNG', GETDATE())";

                SqlParameter[] param =
                {
            new SqlParameter("@MaKH", kh.MaKH),
            new SqlParameter("@Ten", kh.TenChuHo),
            new SqlParameter("@DiaChi", kh.DiaChi),
            new SqlParameter("@SDT", kh.SDT)
        };

                return DatabaseHelper.ExecuteNonQuery(sql, param);

        }

        public bool IsPhoneExist(string sdt)
        {
            string sql = "SELECT COUNT(*) FROM KhachHang WHERE SDT = @SDT";


            object result = DatabaseHelper.ExecuteScalar(
                sql,
                new SqlParameter[]
                {
                  new SqlParameter("@SDT", sdt)
                }
                );
            return Convert.ToInt32(result) > 0;
        }

        public int Update(KhachHangDTO kh)
        {
            string sql = @"
                UPDATE KhachHang
                SET TenChuHo=@Ten,
                    DiaChi=@DiaChi,
                    SDT=@SDT
                WHERE MaKH=@MaKH";

            SqlParameter[] param =
            {
                new SqlParameter("@MaKH", kh.MaKH),
                new SqlParameter("@Ten", kh.TenChuHo),
                new SqlParameter("@DiaChi", kh.DiaChi),
                new SqlParameter("@SDT", kh.SDT)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, param);
        }

        public int Delete(string maKH)
        {
                string sql = @"
            UPDATE KhachHang
            SET TrangThai = 'NGUNG_SU_DUNG'
            WHERE MaKH=@MaKH";

                SqlParameter[] param =
                {
            new SqlParameter("@MaKH", maKH)
        };

            return DatabaseHelper.ExecuteNonQuery(sql, param);

        }

    }
}
