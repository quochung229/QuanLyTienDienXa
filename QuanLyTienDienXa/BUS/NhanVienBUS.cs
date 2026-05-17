using QuanLyTienDienXa.DAL;
using QuanLyTienDienXa.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTienDienXa.BUS
{
    public class NhanVienBUS
    {


        private NhanVienDAL dal = new NhanVienDAL();

        public DataTable DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                throw new Exception("Tên đăng nhập không được để trống");
            }

            if (string.IsNullOrWhiteSpace(matKhau))
            {
                throw new Exception("Mật khẩu không được để trống");
            }

            return dal.DangNhap(tenDangNhap.Trim(), matKhau.Trim());
        }

        public DataTable LayDanhSachNhanVien()
        {
            return dal.LayDanhSachNhanVien();
        }

        public bool ThemNhanVien(NhanVienDTO nv)
        {
            if (string.IsNullOrWhiteSpace(nv.MaNV))
            {
                throw new Exception("Mã nhân viên không được để trống");
            }

            if (string.IsNullOrWhiteSpace(nv.TenDangNhap))
            {
                throw new Exception("Tên đăng nhập không được để trống");
            }

            if (string.IsNullOrWhiteSpace(nv.MatKhau))
            {
                throw new Exception("Mật khẩu không được để trống");
            }

            if (string.IsNullOrWhiteSpace(nv.HoTen))
            {
                throw new Exception("Họ tên nhân viên không được để trống");
            }

            if (nv.VaiTro != "ADMIN" && nv.VaiTro != "NHAN_VIEN")
            {
                throw new Exception("Vai trò nhân viên không hợp lệ");
            }

            if (dal.KiemTraTenDangNhapTonTai(nv.TenDangNhap))
            {
                throw new Exception("Tên đăng nhập đã tồn tại");
            }

            return dal.ThemNhanVien(nv) > 0;
        }

        public bool CapNhatNhanVien(NhanVienDTO nv)
        {
            if (string.IsNullOrWhiteSpace(nv.MaNV))
            {
                throw new Exception("Mã nhân viên không hợp lệ");
            }

            if (string.IsNullOrWhiteSpace(nv.HoTen))
            {
                throw new Exception("Họ tên nhân viên không được để trống");
            }

            if (nv.VaiTro != "ADMIN" && nv.VaiTro != "NHAN_VIEN")
            {
                throw new Exception("Vai trò nhân viên không hợp lệ");
            }

            return dal.CapNhatNhanVien(nv) > 0;
        }

        public bool DoiMatKhau(string maNV, string matKhauMoi, string xacNhanMatKhau)
        {
            if (string.IsNullOrWhiteSpace(maNV))
            {
                throw new Exception("Mã nhân viên không hợp lệ");
            }

            if (string.IsNullOrWhiteSpace(matKhauMoi))
            {
                throw new Exception("Mật khẩu mới không được để trống");
            }

            if (matKhauMoi != xacNhanMatKhau)
            {
                throw new Exception("Mật khẩu xác nhận không khớp");
            }

            return dal.DoiMatKhau(maNV, matKhauMoi) > 0;
        }

      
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

        public bool Insert(NhanVienDTO nv)
        {
            ValidateNhanVien(nv, true);
            return dal.Insert(nv) > 0;
        }

        public bool Update(NhanVienDTO nv)
        {
            ValidateNhanVien(nv, false);
            return dal.Update(nv) > 0;
        }

        public bool KhoaTaiKhoan(string maNV)
        {
            if (string.IsNullOrWhiteSpace(maNV))
                throw new Exception("Vui lòng chọn nhân viên cần khóa.");

            return dal.UpdateTrangThai(maNV, false) > 0;
        }

        public bool MoKhoaTaiKhoan(string maNV)
        {
            if (string.IsNullOrWhiteSpace(maNV))
                throw new Exception("Vui lòng chọn nhân viên cần mở khóa.");

            return dal.UpdateTrangThai(maNV, true) > 0;
        }

        public bool DoiMatKhau(string maNV, string matKhauMoi)
        {
            if (string.IsNullOrWhiteSpace(maNV))
                throw new Exception("Vui lòng chọn nhân viên cần đổi mật khẩu.");

            if (string.IsNullOrWhiteSpace(matKhauMoi))
                throw new Exception("Mật khẩu mới không được để trống.");

            if (matKhauMoi.Length < 4)
                throw new Exception("Mật khẩu nên có ít nhất 4 ký tự.");

            return dal.UpdateMatKhau(maNV, matKhauMoi) > 0;
        }

        private void ValidateNhanVien(NhanVienDTO nv, bool isInsert)
        {
            if (nv == null)
                throw new Exception("Dữ liệu nhân viên không hợp lệ.");

            if (string.IsNullOrWhiteSpace(nv.MaNV))
                throw new Exception("Mã nhân viên không được để trống.");

            if (string.IsNullOrWhiteSpace(nv.TenDangNhap))
                throw new Exception("Tên đăng nhập không được để trống.");

            if (string.IsNullOrWhiteSpace(nv.HoTen))
                throw new Exception("Họ tên không được để trống.");

            if (isInsert && string.IsNullOrWhiteSpace(nv.MatKhau))
                throw new Exception("Mật khẩu không được để trống.");

            if (isInsert && dal.ExistsMaNV(nv.MaNV))
                throw new Exception("Mã nhân viên đã tồn tại.");

            if (isInsert && dal.ExistsTenDangNhap(nv.TenDangNhap))
                throw new Exception("Tên đăng nhập đã tồn tại.");

            if (!isInsert && dal.ExistsTenDangNhapKhacMaNV(nv.TenDangNhap, nv.MaNV))
                throw new Exception("Tên đăng nhập đã được nhân viên khác sử dụng.");

            if (nv.VaiTro != "ADMIN" && nv.VaiTro != "NHAN_VIEN")
                throw new Exception("Vai trò không hợp lệ.");

            if (!string.IsNullOrWhiteSpace(nv.Email))
            {
                if (!IsEmailHopLe(nv.Email))
                    throw new Exception("Email không hợp lệ.");
            }
        }

        private bool IsEmailHopLe(string email)
        {
            return Regex.IsMatch(
                email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$"
            );
        }



    }
}
