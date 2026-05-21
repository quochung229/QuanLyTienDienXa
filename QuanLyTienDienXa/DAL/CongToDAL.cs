using QuanLyTienDienXa.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTienDienXa.DAL
{
    public class CongToDAL
    {
        public DataTable GetAll()
        {
            string sql = @"
                SELECT ct.*, hd.MaKH
                FROM CongToDien ct
                JOIN HopDongDien hd ON ct.MaHD = hd.MaHD";

            return DatabaseHelper.ExecuteQuery(sql);
        }


        public int Insert(CongToDTO ct)
        {
            string sql = @"
        INSERT INTO CongToDien
        (MaCT, MaHD, LoaiCT, NgayLapDat, ChiSoBanDau, TinhTrang, SoSerial)
        VALUES
        (@Ma, @MaHD, @Loai, @Ngay, @ChiSo, @TinhTrang, @Serial)";

            SqlParameter[] p =
            {
        new SqlParameter("@Ma", ct.MaCT),
        new SqlParameter("@MaHD", ct.MaHD),
        new SqlParameter("@Loai", ct.LoaiCT),
        new SqlParameter("@Ngay", ct.NgayLapDat),
        new SqlParameter("@ChiSo", ct.ChiSoBanDau),
        new SqlParameter("@TinhTrang", ct.TinhTrang),
        new SqlParameter("@Serial", ct.SoSerial)
    };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }
        public int Update(CongToDTO ct)
        {
            string sql = @"
            UPDATE CongToDien
            SET LoaiCT=@Loai,
                NgayLapDat=@Ngay,
                ChiSoBanDau=@ChiSo,
                TinhTrang=@TinhTrang,
                SoSerial=@Serial
            WHERE MaCT=@Ma";

            SqlParameter[] p =
            {
                new SqlParameter("@Ma", ct.MaCT),
                new SqlParameter("@Loai", ct.LoaiCT),
                new SqlParameter("@Ngay", ct.NgayLapDat),
                new SqlParameter("@ChiSo", ct.ChiSoBanDau),
                new SqlParameter("@TinhTrang", ct.TinhTrang),
                new SqlParameter("@Serial", ct.SoSerial)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }

        public bool IsSerialExist(string serial)
        {
            string sql = "SELECT COUNT(*) FROM CongToDien WHERE SoSerial = @Serial";

            object result = DatabaseHelper.ExecuteScalar(
                sql,
                new SqlParameter[]
                {
            new SqlParameter("@Serial", serial)
                }
            );

            return Convert.ToInt32(result) > 0;
        }

        public int Delete(string ma)
        {
            string sql = @"
        UPDATE CongToDien
        SET TinhTrang='DA_THAY'
        WHERE MaCT=@Ma";

            SqlParameter[] p =
            {
        new SqlParameter("@Ma", ma)
    };

            return DatabaseHelper.ExecuteNonQuery(sql, p);
        }


        public DataTable Search(string keyword)
        {
            string sql = @"
        SELECT ct.MaCT, ct.MaHD, ct.LoaiCT, ct.NgayLapDat,
               ct.ChiSoBanDau, ct.TinhTrang, ct.SoSerial
        FROM CongToDien ct
        WHERE ct.MaCT LIKE @kw
           OR ct.MaHD LIKE @kw
           OR ct.SoSerial LIKE @kw
           OR ct.LoaiCT LIKE @kw";

            SqlParameter[] param =
            {
        new SqlParameter("@kw", "%" + keyword + "%")
    };

            return DatabaseHelper.ExecuteQuery(sql, param);
        }

    }
}
