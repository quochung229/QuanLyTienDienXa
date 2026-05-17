using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.DTO
{
    public class CurrentUser
    {
        public static string MaNV { get; set; }
        public static string TenDangNhap { get; set; }
        public static string HoTen { get; set; }
        public static string VaiTro { get; set; }

        public static bool LaAdmin()
        {
            return VaiTro == "ADMIN";
        }

        public static bool LaNhanVien()
        {
            return VaiTro == "NHAN_VIEN";
        }

        public static void Clear()
        {
            MaNV = null;
            TenDangNhap = null;
            HoTen = null;
            VaiTro = null;
        }

    }
}
