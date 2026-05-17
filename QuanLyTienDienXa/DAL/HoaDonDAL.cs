using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.DAL
{
    public class HoaDonDAL
    {

            public DataTable GetAll()
            {
                string sql = @"
                SELECT *
                FROM v_HoaDon
                ORDER BY Nam DESC, Thang DESC, NgayLap DESC";

                return DatabaseHelper.ExecuteQuery(sql);
            }

            public DataTable Search(string keyword)
            {
                string sql = @"
                SELECT *
                FROM v_HoaDon
                WHERE MaHoaDon LIKE @kw
                   OR MaKH LIKE @kw
                   OR TenChuHo LIKE @kw
                   OR MaHD LIKE @kw
                ORDER BY Nam DESC, Thang DESC, NgayLap DESC";

                SqlParameter[] p =
                {
                new SqlParameter("@kw", "%" + keyword + "%")
            };

                return DatabaseHelper.ExecuteQuery(sql, p);
            }

            public DataTable GetChiTietHoaDon(string maHoaDon)
            {
                string sql = @"
                SELECT 
                    ct.MaCTHD,
                    ct.MaHoaDon,
                    ct.MaBacGia,
                    ct.Bac,
                    ct.SoKWhTinh,
                    ct.DonGia,
                    ct.ThanhTien
                FROM CT_HoaDon ct
                WHERE ct.MaHoaDon = @MaHoaDon
                ORDER BY ct.Bac";

                SqlParameter[] p =
                {
                new SqlParameter("@MaHoaDon", maHoaDon)
            };

                return DatabaseHelper.ExecuteQuery(sql, p);
            }

            public DataTable LapHoaDonTuChiSo(string maChiSo)
            {
                SqlParameter[] p =
                {
                new SqlParameter("@MaChiSo", maChiSo)
            };

                return DatabaseHelper.ExecuteStoredProcedure("sp_LapHoaDonTuChiSo", p);
            }

            public DataTable GetChiSoChuaLapHoaDon()
            {
                string sql = @"
                SELECT 
                    cs.MaChiSo,
                    cs.MaCT,
                    cs.Thang,
                    cs.Nam,
                    cs.TrangThai
                FROM ChiSoDien cs
                WHERE cs.TrangThai = 'DA_GHI'
                  AND NOT EXISTS (
                      SELECT 1 
                      FROM HoaDon hd 
                      WHERE hd.MaChiSo = cs.MaChiSo
                  )
                ORDER BY cs.Nam DESC, cs.Thang DESC";

                return DatabaseHelper.ExecuteQuery(sql);
            }

            public object GetSoTienConNo(string maHoaDon)
            {
                string sql = @"
                SELECT SoTienConNo
                FROM v_HoaDon
                WHERE MaHoaDon = @MaHoaDon";

                SqlParameter[] p =
                {
                new SqlParameter("@MaHoaDon", maHoaDon)
            };

                return DatabaseHelper.ExecuteScalar(sql, p);
            }

            public int ThanhToanHoaDon(string maHoaDon, string maNV, decimal soTien, string hinhThucTT)
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    SqlTransaction tran = conn.BeginTransaction();

                    try
                    {
                        string insertSql = @"
                        INSERT INTO ThanhToan
                        (
                            MaHoaDon,
                            MaNV,
                            SoTien,
                            NgayTT,
                            HinhThucTT,
                            
                            TrangThai
                        )
                        VALUES
                        (
                            @MaHoaDon,
                            @MaNV,
                            @SoTien,
                            GETDATE(),
                            @HinhThucTT,
                         
                            'HIEU_LUC'
                        )";

                        SqlCommand cmdInsert = new SqlCommand(insertSql, conn, tran);
                        cmdInsert.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                        cmdInsert.Parameters.AddWithValue("@MaNV", maNV);
                        cmdInsert.Parameters.AddWithValue("@SoTien", soTien);
                        cmdInsert.Parameters.AddWithValue("@HinhThucTT", hinhThucTT);

                        

                        int result = cmdInsert.ExecuteNonQuery();

                        string updateSql = @"
                        UPDATE HoaDon
                        SET TrangThai =
                            CASE
                                WHEN (
                                    SELECT ISNULL(SUM(SoTien), 0)
                                    FROM ThanhToan
                                    WHERE MaHoaDon = @MaHoaDon
                                      AND TrangThai = 'HIEU_LUC'
                                ) >= TongTien THEN 'DA_THANH_TOAN'
                                WHEN GETDATE() > HanTT THEN 'QUA_HAN'
                                ELSE 'CHUA_THANH_TOAN'
                            END
                        WHERE MaHoaDon = @MaHoaDon";

                        SqlCommand cmdUpdate = new SqlCommand(updateSql, conn, tran);
                        cmdUpdate.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                        cmdUpdate.ExecuteNonQuery();

                        tran.Commit();
                        return result;
                    }
                    catch
                    {
                        tran.Rollback();
                        throw;
                    }
                }
            }

            public int CapNhatHoaDonQuaHan()
            {
                return DatabaseHelper.ExecuteNonQuery("EXEC sp_CapNhatHoaDonQuaHan");
            }

        }
    }

