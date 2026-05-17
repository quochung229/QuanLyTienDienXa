using QuanLyTienDienXa.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.BUS
{
    public class HoaDonBUS
    {
        private HoaDonDAL dal = new HoaDonDAL();

        public DataTable GetAll()
        {
            dal.CapNhatHoaDonQuaHan();
            return dal.GetAll();
        }

        public DataTable Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return GetAll();

            return dal.Search(keyword.Trim());
        }

        public DataTable GetChiTietHoaDon(string maHoaDon)
        {
            if (string.IsNullOrWhiteSpace(maHoaDon))
                throw new Exception("Mã hóa đơn không hợp lệ.");

            return dal.GetChiTietHoaDon(maHoaDon);
        }

        public DataTable LapHoaDonTuChiSo(string maChiSo)
        {
            if (string.IsNullOrWhiteSpace(maChiSo))
                throw new Exception("Vui lòng nhập mã chỉ số điện.");

            return dal.LapHoaDonTuChiSo(maChiSo.Trim());
        }

        public DataTable GetChiSoChuaLapHoaDon()
        {
            return dal.GetChiSoChuaLapHoaDon();
        }

        public bool ThanhToanHoaDon(string maHoaDon, string maNV, string soTienText, string hinhThucTT)
        {
            if (string.IsNullOrWhiteSpace(maHoaDon))
                throw new Exception("Vui lòng chọn hóa đơn cần thanh toán.");

            if (string.IsNullOrWhiteSpace(maNV))
                throw new Exception("Không xác định được nhân viên thanh toán.");

            if (string.IsNullOrWhiteSpace(hinhThucTT))
                throw new Exception("Vui lòng chọn hình thức thanh toán.");

            object objConNo = dal.GetSoTienConNo(maHoaDon);

            if (objConNo == null || objConNo == DBNull.Value)
                throw new Exception("Không lấy được số tiền còn nợ của hóa đơn.");

            decimal conNo = Convert.ToDecimal(objConNo);

            if (conNo <= 0)
                throw new Exception("Hóa đơn này đã được thanh toán hoặc không còn nợ.");

            decimal soTien;

            if (!decimal.TryParse(soTienText, out soTien))
                throw new Exception("Số tiền thanh toán không hợp lệ.");

            if (soTien <= 0)
                throw new Exception("Số tiền thanh toán phải lớn hơn 0.");

            // Vì hệ thống của bạn không hỗ trợ thanh toán một phần
            if (soTien != conNo)
                throw new Exception("Số tiền thanh toán phải bằng đúng số tiền còn nợ.");

            return dal.ThanhToanHoaDon(maHoaDon, maNV, soTien, hinhThucTT) > 0;
        }

    }
}
