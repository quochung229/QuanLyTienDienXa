using QuanLyTienDienXa.DAL;
using QuanLyTienDienXa.DTO;
using System;
using System.Data;
using System.Text.RegularExpressions;

namespace QuanLyTienDienXa.BUS
{
    public class CongToBUS
    {
        private CongToDAL dal = new CongToDAL();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public DataTable Search(string keyword)
        {
            return dal.Search(keyword);
        }

        // ==========================
        // INSERT
        // ==========================
        public bool Insert(string ma, string mahd, string loai,
                           DateTime ngay, int chisodau,
                           string tinhtrang, string serial)
        {
            ValidateCongTo(ma, mahd, chisodau, serial);

            CongToDTO ct = new CongToDTO()
            {
                MaCT = ma.Trim(),
                MaHD = mahd,
                LoaiCT = loai?.Trim(),
                NgayLapDat = ngay,
                ChiSoBanDau = chisodau,
                TinhTrang = tinhtrang,
                SoSerial = serial.Trim()
            };

            return dal.Insert(ct) > 0;
        }

        // ==========================
        // UPDATE
        // ==========================
        public bool Update(string ma, string mahd,
                           string loai,
                           DateTime ngay,
                           int chisodau,
                           string tinhtrang,
                           string serial)
        {
            ValidateCongTo(ma, mahd, chisodau, serial);

            CongToDTO ct = new CongToDTO()
            {
                MaCT = ma.Trim(),
                MaHD = mahd,
                LoaiCT = loai?.Trim(),
                NgayLapDat = ngay,
                ChiSoBanDau = chisodau,
                TinhTrang = tinhtrang,
                SoSerial = serial.Trim()
            };

            return dal.Update(ct) > 0;
        }

        public bool Delete(string ma)
        {
            return dal.Delete(ma) > 0;
        }

        // ==========================
        // VALIDATE
        // ==========================
        private void ValidateCongTo(string ma, string mahd, int chisodau, string serial)
        {
            // Mã công tơ
            if (string.IsNullOrWhiteSpace(ma))
                throw new Exception("Mã công tơ không được để trống");

            // VD: CT001
            if (!Regex.IsMatch(ma, @"^CT\d{3,}$"))
                throw new Exception("Mã công tơ phải dạng CT001, CT002...");

            // Hợp đồng
            if (string.IsNullOrWhiteSpace(mahd))
                throw new Exception("Chưa chọn hợp đồng điện");

            // Chỉ số ban đầu
            if (chisodau < 0)
                throw new Exception("Chỉ số ban đầu phải >= 0");

            // Serial
            if (string.IsNullOrWhiteSpace(serial))
                throw new Exception("Số serial không được trống");

            if (!Regex.IsMatch(serial, @"^[A-Za-z0-9]+$"))
                throw new Exception("Serial chỉ gồm chữ và số");

            // Check trùng serial (quan trọng)
            if (dal.IsSerialExist(serial))
                throw new Exception("Serial công tơ đã tồn tại");
        }
    }
}
