using QuanLyTienDienXa.DAL;
using QuanLyTienDienXa.DTO;
using System;
using System.Data;
using System.Text.RegularExpressions;

namespace QuanLyTienDienXa.BUS
{
    public class HopDongDienBUS
    {
        private HopDongDienDAL dal = new HopDongDienDAL();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public DataTable Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return dal.GetAll();

            return dal.Search(keyword.Trim());
        }

        public DataTable GetKhachHangDangSuDung()
        {
            return dal.GetKhachHangDangSuDung();
        }

        // ==========================
        // THÊM HỢP ĐỒNG
        // ==========================
        public bool Insert(HopDongDienDTO hd)
        {
            ValidateHopDong(hd, true);

            ChuanHoaDuLieu(hd);

            return dal.Insert(hd) > 0;
        }

        // ==========================
        // SỬA HỢP ĐỒNG
        // ==========================
        public bool Update(HopDongDienDTO hd)
        {
            ValidateHopDong(hd, false);

            ChuanHoaDuLieu(hd);

            return dal.Update(hd) > 0;
        }

        // ==========================
        // TẠM NGỪNG HỢP ĐỒNG
        // ==========================
        public bool TamNgung(string maHD)
        {
            if (string.IsNullOrWhiteSpace(maHD))
                throw new Exception("Vui lòng chọn hợp đồng cần tạm ngừng.");

            if (!dal.IsExistsMaHD(maHD))
                throw new Exception("Hợp đồng không tồn tại.");

            return dal.UpdateTrangThai(maHD.Trim(), "TAM_NGUNG", null) > 0;
        }

        // ==========================
        // THANH LÝ HỢP ĐỒNG
        // ==========================
        public bool ThanhLy(string maHD)
        {
            if (string.IsNullOrWhiteSpace(maHD))
                throw new Exception("Vui lòng chọn hợp đồng cần thanh lý.");

            maHD = maHD.Trim();

            if (!dal.IsExistsMaHD(maHD))
                throw new Exception("Hợp đồng không tồn tại.");

            if (dal.CoHoaDonChuaThanhToan(maHD))
                throw new Exception("Hợp đồng còn hóa đơn chưa thanh toán hoặc quá hạn, không thể thanh lý.");

            return dal.UpdateTrangThai(maHD, "DA_THANH_LY", DateTime.Now) > 0;
        }

        // ==========================
        // HỦY HỢP ĐỒNG
        // ==========================
        public bool Huy(string maHD)
        {
            if (string.IsNullOrWhiteSpace(maHD))
                throw new Exception("Vui lòng chọn hợp đồng cần hủy.");

            maHD = maHD.Trim();

            if (!dal.IsExistsMaHD(maHD))
                throw new Exception("Hợp đồng không tồn tại.");

            if (dal.CoCongTo(maHD))
                throw new Exception("Hợp đồng đã có công tơ, không nên hủy. Hãy tạm ngừng hoặc thanh lý hợp đồng.");

            return dal.UpdateTrangThai(maHD, "DA_HUY", DateTime.Now) > 0;
        }

        // ==========================
        // VALIDATE CHÍNH
        // ==========================
        private void ValidateHopDong(HopDongDienDTO hd, bool isInsert)
        {
            if (hd == null)
                throw new Exception("Dữ liệu hợp đồng không hợp lệ.");

            // Mã hợp đồng
            if (string.IsNullOrWhiteSpace(hd.MaHD))
                throw new Exception("Mã hợp đồng không được để trống.");

            if (!Regex.IsMatch(hd.MaHD.Trim(), @"^HD\d{3,}$"))
                throw new Exception("Mã hợp đồng phải đúng định dạng HD001, HD002...");

            if (isInsert && dal.IsExistsMaHD(hd.MaHD.Trim()))
                throw new Exception("Mã hợp đồng đã tồn tại.");

            // Khách hàng
            if (string.IsNullOrWhiteSpace(hd.MaKH))
                throw new Exception("Vui lòng chọn khách hàng.");

            if (!dal.KhachHangTonTai(hd.MaKH.Trim()))
                throw new Exception("Khách hàng không tồn tại.");

            // Một khách hàng không nên có nhiều hợp đồng đang hiệu lực
            if (isInsert && dal.KhachHangCoHopDongHieuLuc(hd.MaKH.Trim()))
                throw new Exception("Khách hàng này đã có hợp đồng đang hiệu lực.");

            if (!isInsert && dal.KhachHangCoHopDongHieuLucKhac(hd.MaKH.Trim(), hd.MaHD.Trim()))
                throw new Exception("Khách hàng này đã có hợp đồng đang hiệu lực khác.");

            // Ngày tháng
            if (hd.NgayKy > DateTime.Now.AddDays(1))
                throw new Exception("Ngày ký không được lớn hơn ngày hiện tại.");

            if (hd.NgayBatDau < hd.NgayKy.Date.AddDays(-1))
                throw new Exception("Ngày bắt đầu không nên nhỏ hơn ngày ký.");

            if (hd.NgayKetThuc.HasValue && hd.NgayKetThuc.Value < hd.NgayBatDau)
                throw new Exception("Ngày kết thúc không được nhỏ hơn ngày bắt đầu.");

            // Địa điểm
            if (string.IsNullOrWhiteSpace(hd.DiaDiem))
                throw new Exception("Địa điểm sử dụng điện không được để trống.");

            // Số hộ dùng chung
            if (hd.SoHoDungChung < 1)
                throw new Exception("Số hộ dùng chung phải lớn hơn hoặc bằng 1.");

            // Enum theo SQL
            if (!IsMucDichHopLe(hd.MucDichSD))
                throw new Exception("Mục đích sử dụng điện không hợp lệ.");

            if (!IsCapDienApHopLe(hd.CapDienAp))
                throw new Exception("Cấp điện áp không hợp lệ.");

            if (!IsHinhThucTTHopLe(hd.HinhThucTT))
                throw new Exception("Hình thức thanh toán không hợp lệ.");

            if (!IsTrangThaiHopLe(hd.TrangThai))
                throw new Exception("Trạng thái hợp đồng không hợp lệ.");

            // Mã số thuế
            ValidateMaSoThue(hd);
        }

        // ==========================
        // VALIDATE MÃ SỐ THUẾ
        // ==========================
        private void ValidateMaSoThue(HopDongDienDTO hd)
        {
            bool batBuocMaSoThue =
                hd.MucDichSD == "KINH_DOANH" ||
                hd.MucDichSD == "SAN_XUAT";

            if (batBuocMaSoThue && string.IsNullOrWhiteSpace(hd.MaSoThue))
            {
                throw new Exception("Hợp đồng kinh doanh hoặc sản xuất cần nhập mã số thuế.");
            }

            if (!string.IsNullOrWhiteSpace(hd.MaSoThue))
            {
                string mst = hd.MaSoThue.Trim();

                // Mã số thuế thường là 10 hoặc 13 chữ số
                if (!Regex.IsMatch(mst, @"^\d{10}(\d{3})?$"))
                    throw new Exception("Mã số thuế phải gồm 10 hoặc 13 chữ số.");
            }
        }

        // ==========================
        // CHUẨN HÓA DỮ LIỆU
        // ==========================
        private void ChuanHoaDuLieu(HopDongDienDTO hd)
        {
            hd.MaHD = hd.MaHD.Trim();
            hd.MaKH = hd.MaKH.Trim();
            hd.DiaDiem = hd.DiaDiem?.Trim();
            hd.MucDichSD = hd.MucDichSD?.Trim();
            hd.CapDienAp = hd.CapDienAp?.Trim();
            hd.HinhThucTT = hd.HinhThucTT?.Trim();
            hd.TrangThai = hd.TrangThai?.Trim();
            hd.MaSoThue = string.IsNullOrWhiteSpace(hd.MaSoThue) ? null : hd.MaSoThue.Trim();
        }

        // ==========================
        // CHECK ENUM
        // ==========================
        private bool IsMucDichHopLe(string value)
        {
            return value == "SINH_HOAT"
                || value == "KINH_DOANH"
                || value == "SAN_XUAT"
                || value == "HANH_CHINH";
        }

        private bool IsCapDienApHopLe(string value)
        {
            return value == "TU_110KV_TRO_LEN"
                || value == "TU_22KV_DEN_DUOI_110KV"
                || value == "TU_6KV_DEN_DUOI_22KV"
                || value == "DUOI_6KV";
        }

        private bool IsHinhThucTTHopLe(string value)
        {
            return value == "TIEN_MAT"
                || value == "CHUYEN_KHOAN"
                || value == "VI_DIEN_TU"
                || value == "THU_HO";
        }

        private bool IsTrangThaiHopLe(string value)
        {
            return value == "DANG_HIEU_LUC"
                || value == "TAM_NGUNG"
                || value == "DA_THANH_LY"
                || value == "DA_HUY";
        }
    }
}