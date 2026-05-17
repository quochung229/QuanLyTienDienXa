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
    public class KhachHangBUS
    {
        private KhachHangDAL dal = new KhachHangDAL();

        public DataTable GetAll()
        {
            return dal.GetAll();
        }

        public DataTable Search(string keyword)
        {
            return dal.Search(keyword);
        }

        public bool Insert(string ma, string ten, string diachi, string sdt)
        {
            if (string.IsNullOrWhiteSpace(ma))
                throw new Exception("Mã KH không được trống");

            if (string.IsNullOrWhiteSpace(ten))
                throw new Exception("Tên chủ hộ không được trống");

            KhachHangDTO kh = new KhachHangDTO()
            {
                MaKH = ma,
                TenChuHo = ten,
                DiaChi = diachi,
                SDT = sdt,
                TrangThai = true
            };

            return dal.Insert(kh) > 0;
        }

        public bool Update(string ma, string ten, string diachi, string sdt)
        {
            KhachHangDTO kh = new KhachHangDTO()
            {
                MaKH = ma,
                TenChuHo = ten,
                DiaChi = diachi,
                SDT = sdt
            };

            return dal.Update(kh) > 0;
        }

        public bool Delete(string ma)
        {
            return dal.Delete(ma) > 0;
        }

    }
}
