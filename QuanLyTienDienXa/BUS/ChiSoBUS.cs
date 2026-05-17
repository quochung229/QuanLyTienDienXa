using QuanLyTienDienXa.DAL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTienDienXa.BUS
{
    
    public class ChiSoBUS
    {
        private ChiSoDAL dal = new ChiSoDAL();
        public bool IsExists(string ma)
        {
            string sql = "SELECT COUNT(*) FROM ChiSoDien WHERE MaChiSo=@Ma";

            SqlParameter[] p =
            {
        new SqlParameter("@Ma", ma)
    };

            return (int)DatabaseHelper.ExecuteScalar(sql, p) > 0;
        }
        public string GenerateMaChiSo(string maCT, int thang, int nam)
        {
            return $"CS_{maCT}_{thang}_{nam}";
        }
        public bool Exists(string maCT, int thang, int nam)
        {
            string sql = @"
        SELECT COUNT(*) 
        FROM ChiSoDien 
        WHERE MaCT=@MaCT AND Thang=@Thang AND Nam=@Nam";

            SqlParameter[] p =
            {
                new SqlParameter("@MaCT", maCT),
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam)
            };

            return (int)DatabaseHelper.ExecuteScalar(sql, p) > 0;
        }
        public int GetLastChiSoMoi(string maCT)
        {
                string sql = @"
            SELECT TOP 1 ct.ChiSoMoi
            FROM CT_ChiSoDien ct
            JOIN ChiSoDien cs ON ct.MaChiSo = cs.MaChiSo
            WHERE cs.MaCT = @MaCT
            ORDER BY cs.Nam DESC, cs.Thang DESC";

            SqlParameter[] p =
            {
                new SqlParameter("@MaCT", maCT)
            };

            object kq = DatabaseHelper.ExecuteScalar(sql, p);

            return kq == null ? 0 : Convert.ToInt32(kq);
        }
        public int GetChiSoThangTruoc(string maCT, int thang, int nam)
        {
            string sql = @"
            SELECT TOP 1 ct.ChiSoMoi
            FROM CT_ChiSoDien ct
            JOIN ChiSoDien cs ON ct.MaChiSo = cs.MaChiSo
            WHERE cs.MaCT = @MaCT
            AND (
                (cs.Nam = @Nam AND cs.Thang = @Thang - 1)
                OR (cs.Nam = @Nam - 1 AND @Thang = 1 AND cs.Thang = 12)
            )";

            SqlParameter[] p =
            {
                new SqlParameter("@MaCT", maCT),
                new SqlParameter("@Thang", thang),
                new SqlParameter("@Nam", nam)
            };

            object kq = DatabaseHelper.ExecuteScalar(sql, p);

            return kq == null ? 0 : Convert.ToInt32(kq);
        }
        public int GetChiSoCuTuDong(string maCT, int thang, int nam, string khungGio)
        {
            return dal.GetChiSoCuTuDong(maCT, thang, nam, khungGio);
        }

    }
}
