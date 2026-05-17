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

        public bool Insert(HopDongDienDTO hd)
        {
            Validate(hd, true);
            return dal.Insert(hd) > 0;
        }

        public bool Update(HopDongDienDTO hd)
        {
            Validate(hd, false);
            return dal.Update(hd) > 0;
        }

        public bool TamNgung(string maHD)
        {
            if (string.IsNullOrWhiteSpace(maHD))
                throw new Exception("Vui lòng chọn hợp đồng cần tạm ngừng.");

            return dal.UpdateTrangThai(maHD, "TAM_NGUNG", null) > 0;
        }

        public bool ThanhLy(string maHD)
        {
            if (string.IsNullOrWhiteSpace(maHD))
                throw new Exception("Vui lòng chọn hợp đồng cần thanh lý.");

            if (dal.CoHoaDonChuaThanhToan(maHD))
                throw new Exception("Hợp đồng còn hóa đơn chưa thanh toán, không thể thanh lý.");

            return dal.UpdateTrangThai(maHD, "DA_THANH_LY", DateTime.Now) > 0;
        }

        public bool Huy(string maHD)
        {
            if (string.IsNullOrWhiteSpace(maHD))
                throw new Exception("Vui lòng chọn hợp đồng cần hủy.");

            if (dal.CoCongTo(maHD))
                throw new Exception("Hợp đồng đã có công tơ, không nên hủy. Hãy tạm ngừng hoặc thanh lý hợp đồng.");

            return dal.UpdateTrangThai(maHD, "DA_HUY", DateTime.Now) > 0;
        }

        private void Validate(HopDongDienDTO hd, bool isInsert)
        {
            if (hd == null)
                throw new Exception("Dữ liệu hợp đồng không hợp lệ.");

            if (string.IsNullOrWhiteSpace(hd.MaHD))
                throw new Exception("Mã hợp đồng không được để trống.");

            if (isInsert && dal.IsExistsMaHD(hd.MaHD))
                throw new Exception("Mã hợp đồng đã tồn tại.");

            if (string.IsNullOrWhiteSpace(hd.MaKH))
                throw new Exception("Vui lòng chọn khách hàng.");

            if (!dal.KhachHangTonTai(hd.MaKH))
                throw new Exception("Khách hàng không tồn tại.");

            if (hd.SoHoDungChung < 1)
                throw new Exception("Số hộ dùng chung phải lớn hơn hoặc bằng 1.");

            if (hd.NgayKetThuc.HasValue && hd.NgayKetThuc.Value < hd.NgayBatDau)
                throw new Exception("Ngày kết thúc không được nhỏ hơn ngày bắt đầu.");

            if (!IsMucDichHopLe(hd.MucDichSD))
                throw new Exception("Mục đích sử dụng điện không hợp lệ.");

            if (!IsCapDienApHopLe(hd.CapDienAp))
                throw new Exception("Cấp điện áp không hợp lệ.");

            if (!IsHinhThucTTHopLe(hd.HinhThucTT))
                throw new Exception("Hình thức thanh toán không hợp lệ.");

            if (!IsTrangThaiHopLe(hd.TrangThai))
                throw new Exception("Trạng thái hợp đồng không hợp lệ.");

            if ((hd.MucDichSD == "KINH_DOANH" || hd.MucDichSD == "SAN_XUAT")
                && string.IsNullOrWhiteSpace(hd.MaSoThue))
            {
                throw new Exception("Hợp đồng kinh doanh hoặc sản xuất cần nhập mã số thuế.");
            }

        }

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
