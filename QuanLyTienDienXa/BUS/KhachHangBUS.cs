using DocumentFormat.OpenXml.Office2010.Drawing;
using QuanLyTienDienXa.DAL;
using QuanLyTienDienXa.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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
            ValidateKhachHang(ma, ten, sdt);

            KhachHangDTO kh = new KhachHangDTO()
            {
                MaKH = ma.Trim(),
                TenChuHo = ten.Trim(),
                DiaChi = diachi?.Trim(),
                SDT = sdt.Trim(),
                TrangThai = true
            };

            return dal.Insert(kh) > 0;
        }

        private void ValidateKhachHang(string ma, string ten, string sdt)
        {
            // Mã KH
            if (string.IsNullOrWhiteSpace(ma))
                throw new Exception("Mã khách hàng không được để trống");

            if (!Regex.IsMatch(ma, @"^KH\d{3,}$"))
                throw new Exception("Mã khách hàng phải dạng KH001, KH002...");

            // Tên
            if (string.IsNullOrWhiteSpace(ten))
                throw new Exception("Tên chủ hộ không được để trống");

            // SĐT
            if (string.IsNullOrWhiteSpace(sdt))
                throw new Exception("Số điện thoại không được để trống");

            if (!Regex.IsMatch(sdt, @"^\d{10}$"))
                throw new Exception("Số điện thoại phải đúng 10 chữ số");

            // Có thể thêm check trùng
            if (dal.IsPhoneExist(sdt))
                throw new Exception("Số điện thoại đã tồn tại");
        }



        public bool Update(string ma, string ten, string diachi, string sdt)
        {
            ValidateKhachHang(ma, ten, sdt);

            KhachHangDTO kh = new KhachHangDTO()
            {
                MaKH = ma.Trim(),
                TenChuHo = ten.Trim(),
                DiaChi = diachi?.Trim(),
                SDT = sdt.Trim()
            };

            return dal.Update(kh) > 0;
        }


        public bool Delete(string ma)
        {
            return dal.Delete(ma) > 0;
        }

    }
}
