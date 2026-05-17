using QuanLyTienDienXa.DAL;
using QuanLyTienDienXa.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.BUS
{
    public class CongToBUS
    {
        private CongToDAL dal = new CongToDAL();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }


        public bool Insert(string ma, string mahd, string loai,
                          DateTime ngay, int chisodau,
                          string tinhtrang, string serial)
        {
            if (string.IsNullOrWhiteSpace(ma))
                throw new Exception("Mã công tơ không được trống");

            CongToDTO ct = new CongToDTO()
            {
                MaCT = ma,
                MaHD = mahd,
                LoaiCT = loai,
                NgayLapDat = ngay,
                ChiSoBanDau = chisodau,
                TinhTrang = tinhtrang,
                SoSerial = serial
            };

            return dal.Insert(ct) > 0;
        }



        public bool Update(string ma,
                           string loai,
                           DateTime ngay,
                           int chisodau,
                           string tinhtrang,
                           string serial)
        {
            CongToDTO ct = new CongToDTO()
            {
                MaCT = ma,
                LoaiCT = loai,
                NgayLapDat = ngay,
                ChiSoBanDau = chisodau,
                TinhTrang = tinhtrang,
                SoSerial = serial
            };

            return dal.Update(ct) > 0;
        }


        public bool Delete(string ma)
        {
            return dal.Delete(ma) > 0;
        }

        public DataTable Search(string keyword)
        {
            return dal.Search(keyword);
        }

    }
}
