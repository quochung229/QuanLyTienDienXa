using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.DTO
{

    public class NhanVienDTO
    {

        public string MaNV { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public DateTime NgayTao { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }
        public string VaiTro { get; set; }
        public bool TrangThai { get; set; }

    }
}
