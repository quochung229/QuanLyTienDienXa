using QuanLyTienDienXa.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.BUS
{
    public class ThanhToanBUS
    {
        private ThanhToanDAL dal = new ThanhToanDAL();

        public DataTable GetHoaDonCanThanhToan()
        {
            return dal.GetHoaDonCanThanhToan();
        }

        public DataTable SearchHoaDonCanThanhToan(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return dal.GetHoaDonCanThanhToan();

            return dal.SearchHoaDonCanThanhToan(keyword.Trim());
        }

        public DataTable GetLichSuThanhToan()
        {
            return dal.GetLichSuThanhToan();
        }

        public DataTable SearchLichSuThanhToan(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return dal.GetLichSuThanhToan();

            return dal.SearchLichSuThanhToan(keyword.Trim());
        }

    }
}
