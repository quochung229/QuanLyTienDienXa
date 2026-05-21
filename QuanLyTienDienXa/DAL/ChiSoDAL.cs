using QuanLyTienDienXa.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.DAL
{
    public class ChiSoDAL
    {
        public int Insert(ChiSoDTO cs)
        {
            string sql = @"
        INSERT INTO ChiSoDien
        (MaChiSo, MaCT, NgayGhi, Thang, Nam, MaNV)
        VALUES
        (@Ma, @MaCT, GETDATE(), @Thang, @Nam, @MaNV)";

            SqlParameter[] p =
            {
                new SqlParameter("@Ma", cs.MaChiSo),
                new SqlParameter("@MaCT", cs.MaCT),
                new SqlParameter("@Thang", cs.Thang),
                new SqlParameter("@Nam", cs.Nam),
                new SqlParameter("@MaNV", cs.MaNV)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }
        

        public int InsertCT(CTChiSoDTO ct)
        {
            string sql = @"
        INSERT INTO CT_ChiSoDien
        (MaChiSo, KhungGio, ChiSoCu, ChiSoMoi)
        VALUES
        (@Ma, @Khung, @Cu, @Moi)";

            SqlParameter[] p =
            {
                new SqlParameter("@Ma", ct.MaChiSo),
                new SqlParameter("@Khung", ct.KhungGio),
                new SqlParameter("@Cu", ct.ChiSoCu),
                new SqlParameter("@Moi", ct.ChiSoMoi)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }
        public int GetChiSoCuTuDong(string maCT, int thang, int nam, string khungGio)
        {
            string sql = @"
            SELECT TOP 1 ct.ChiSoMoi
            FROM CT_ChiSoDien ct
            JOIN ChiSoDien cs ON ct.MaChiSo = cs.MaChiSo
            WHERE cs.MaCT = @MaCT
              AND ct.KhungGio = @KhungGio
              AND (
                    (cs.Nam = @Nam AND cs.Thang = @Thang - 1)
                    OR
                    (@Thang = 1 AND cs.Nam = @Nam - 1 AND cs.Thang = 12)
                  )
            ORDER BY cs.Nam DESC, cs.Thang DESC";

            SqlParameter[] p =
            {
                new SqlParameter("@MaCT", maCT),
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam),
                new SqlParameter("@KhungGio", khungGio)
            };

            object result = DatabaseHelper.ExecuteScalar(sql, p);

            if (result != null && result != DBNull.Value)
            {
                return Convert.ToInt32(result);
            }

            string sqlChiSoBanDau = @"
            SELECT ChiSoBanDau
            FROM CongToDien
            WHERE MaCT = @MaCT";

                SqlParameter[] p2 =
                {
                    new SqlParameter("@MaCT", maCT)
                };

            object csbd = DatabaseHelper.ExecuteScalar(sqlChiSoBanDau, p2);

            if (csbd == null || csbd == DBNull.Value)
                return 0;

            return Convert.ToInt32(csbd);
        }
       

    }

}
