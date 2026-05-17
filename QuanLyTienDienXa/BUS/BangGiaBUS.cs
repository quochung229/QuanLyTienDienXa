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
    public class BangGiaBUS
    {
        BangGiaDAL dal = new BangGiaDAL();


        public DataTable GetAllBangGia()
        {
            return dal.GetAllBangGia();
        }

        public DataTable SearchBangGia(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return dal.GetAllBangGia();

            return dal.SearchBangGia(keyword.Trim());
        }

        public DataTable GetBacGiaByMaBangGia(string maBangGia)
        {
            if (string.IsNullOrWhiteSpace(maBangGia))
                return new DataTable();

            return dal.GetBacGiaByMaBangGia(maBangGia);
        }

        public bool InsertBangGia(BangGiaDTO bg)
        {
            ValidateBangGia(bg, true);
            return dal.InsertBangGia(bg) > 0;
        }

        public bool UpdateBangGia(BangGiaDTO bg)
        {
            ValidateBangGia(bg, false);
            return dal.UpdateBangGia(bg) > 0;
        }

        public bool NgungBangGia(string maBangGia)
        {
            if (string.IsNullOrWhiteSpace(maBangGia))
                throw new Exception("Vui lòng chọn bảng giá cần ngừng áp dụng.");

            return dal.NgungBangGia(maBangGia) > 0;
        }

        public bool InsertBacGia(BacGiaDienDTO bg)
        {
            ValidateBacGia(bg, true);
            return dal.InsertBacGia(bg) > 0;
        }

        public bool UpdateBacGia(BacGiaDienDTO bg)
        {
            ValidateBacGia(bg, false);
            return dal.UpdateBacGia(bg) > 0;
        }

        public bool NgungBacGia(string maBacGia)
        {
            if (string.IsNullOrWhiteSpace(maBacGia))
                throw new Exception("Vui lòng chọn bậc giá cần ngừng áp dụng.");

            return dal.NgungBacGia(maBacGia) > 0;
        }

        private void ValidateBangGia(BangGiaDTO bg, bool isInsert)
        {
            if (bg == null)
                throw new Exception("Dữ liệu bảng giá không hợp lệ.");

            if (string.IsNullOrWhiteSpace(bg.MaBangGia))
                throw new Exception("Mã bảng giá không được để trống.");

            if (isInsert && dal.ExistsBangGia(bg.MaBangGia))
                throw new Exception("Mã bảng giá đã tồn tại.");

            if (string.IsNullOrWhiteSpace(bg.TenBangGia))
                throw new Exception("Tên bảng giá không được để trống.");

            if (!IsMucDichHopLe(bg.MucDichSD))
                throw new Exception("Mục đích sử dụng không hợp lệ.");

            if (!IsKieuTinhGiaHopLe(bg.KieuTinhGia))
                throw new Exception("Kiểu tính giá không hợp lệ.");

            if (bg.NgayKetThuc.HasValue && bg.NgayKetThuc.Value < bg.NgayApDung)
                throw new Exception("Ngày kết thúc không được nhỏ hơn ngày áp dụng.");
        }

        private void ValidateBacGia(BacGiaDienDTO bg, bool isInsert)
        {
            if (bg == null)
                throw new Exception("Dữ liệu bậc giá không hợp lệ.");

            if (string.IsNullOrWhiteSpace(bg.MaBacGia))
                throw new Exception("Mã bậc giá không được để trống.");

            if (string.IsNullOrWhiteSpace(bg.MaBangGia))
                throw new Exception("Vui lòng chọn bảng giá trước.");

            if (isInsert && dal.ExistsBacGia(bg.MaBacGia))
                throw new Exception("Mã bậc giá đã tồn tại.");

            if (!isInsert && dal.BacGiaDaDungTrongHoaDon(bg.MaBacGia))
                throw new Exception("Bậc giá đã được dùng trong hóa đơn, không nên sửa. Hãy tạo bảng giá mới.");

            if (bg.DonGia < 0)
                throw new Exception("Đơn giá phải lớn hơn hoặc bằng 0.");

            DataTable dtBangGia = dal.GetBangGiaByMa(bg.MaBangGia);

            if (dtBangGia.Rows.Count == 0)
                throw new Exception("Bảng giá không tồn tại.");

            string kieuTinhGia = dtBangGia.Rows[0]["KieuTinhGia"].ToString();

            if (kieuTinhGia == "BAC_THANG")
            {
                ValidateBacThang(bg);
                CheckTrungKhoangKWh(bg, isInsert);
            }
            else if (kieuTinhGia == "THEO_CAP_DIEN_AP")
            {
                ValidateTheoCapDienAp(bg);
            }
            else if (kieuTinhGia == "THEO_KHUNG_GIO")
            {
                ValidateTheoKhungGio(bg);
            }
            else if (kieuTinhGia == "THEO_CAP_DIEN_AP_KHUNG_GIO")
            {
                ValidateTheoCapDienApKhungGio(bg);
            }
            else if (kieuTinhGia == "MOT_GIA")
            {
                // Một giá chỉ cần đơn giá. Các trường khác có thể để trống.
            }
        }

        private void ValidateBacThang(BacGiaDienDTO bg)
        {
            if (!bg.Bac.HasValue || bg.Bac.Value <= 0)
                throw new Exception("Giá bậc thang cần nhập bậc.");

            if (!bg.TuKWh.HasValue || bg.TuKWh.Value <= 0)
                throw new Exception("Giá bậc thang cần nhập Từ kWh lớn hơn 0.");

            if (bg.DenKWh.HasValue && bg.DenKWh.Value < bg.TuKWh.Value)
                throw new Exception("Đến kWh không được nhỏ hơn Từ kWh.");
        }

        private void ValidateTheoCapDienAp(BacGiaDienDTO bg)
        {
            if (string.IsNullOrWhiteSpace(bg.CapDienAp))
                throw new Exception("Kiểu giá theo cấp điện áp cần chọn cấp điện áp.");

            if (!IsCapDienApHopLe(bg.CapDienAp))
                throw new Exception("Cấp điện áp không hợp lệ.");
        }

        private void ValidateTheoKhungGio(BacGiaDienDTO bg)
        {
            if (string.IsNullOrWhiteSpace(bg.KhungGio))
                throw new Exception("Kiểu giá theo khung giờ cần chọn khung giờ.");

            if (!IsKhungGioHopLe(bg.KhungGio))
                throw new Exception("Khung giờ không hợp lệ.");
        }

        private void ValidateTheoCapDienApKhungGio(BacGiaDienDTO bg)
        {
            ValidateTheoCapDienAp(bg);
            ValidateTheoKhungGio(bg);
        }

        private void CheckTrungKhoangKWh(BacGiaDienDTO bg, bool isInsert)
        {
            if (!bg.TuKWh.HasValue)
                return;

            int tuMoi = bg.TuKWh.Value;
            int denMoi = bg.DenKWh.HasValue ? bg.DenKWh.Value : int.MaxValue;

            DataTable dt = dal.GetBacGiaDangHoatDongCungBangGia(bg.MaBangGia);

            foreach (DataRow row in dt.Rows)
            {
                string maCu = row["MaBacGia"].ToString();

                if (!isInsert && maCu == bg.MaBacGia)
                    continue;

                if (row["TuKWh"] == DBNull.Value)
                    continue;

                int tuCu = Convert.ToInt32(row["TuKWh"]);
                int denCu = row["DenKWh"] == DBNull.Value ? int.MaxValue : Convert.ToInt32(row["DenKWh"]);

                bool biTrung = !(denMoi < tuCu || tuMoi > denCu);

                if (biTrung)
                    throw new Exception("Khoảng kWh bị trùng với bậc giá khác trong cùng bảng giá.");
            }
        }

        private bool IsMucDichHopLe(string value)
        {
            return value == "SINH_HOAT"
                || value == "KINH_DOANH"
                || value == "SAN_XUAT"
                || value == "HANH_CHINH";
        }

        private bool IsKieuTinhGiaHopLe(string value)
        {
            return value == "BAC_THANG"
                || value == "MOT_GIA"
                || value == "THEO_KHUNG_GIO"
                || value == "THEO_CAP_DIEN_AP"
                || value == "THEO_CAP_DIEN_AP_KHUNG_GIO";
        }

        private bool IsCapDienApHopLe(string value)
        {
            return value == "TU_110KV_TRO_LEN"
                || value == "TU_22KV_DEN_DUOI_110KV"
                || value == "TU_6KV_DEN_DUOI_22KV"
                || value == "DUOI_6KV";
        }

        private bool IsKhungGioHopLe(string value)
        {
            return value == "TOAN_THOI_GIAN"
                || value == "BINH_THUONG"
                || value == "THAP_DIEM"
                || value == "CAO_DIEM";
        }



    }
}
