using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.DTO
{
    public class HoaDonDTO
    {
        public string MaHoaDon { get; set; }
        public string MaKH { get; set; }
        public string TenChuHo { get; set; }
        public string DiaChi { get; set; }
        public string MaHD { get; set; }
        public string MucDichSD { get; set; }
        public int Thang { get; set; }
        public int Nam { get; set; }
        public int SoDienTieuThu { get; set; }
        public decimal TienDien { get; set; }
        public decimal TienThue { get; set; }
        public decimal TongTien { get; set; }
        public decimal TongDaThanhToan { get; set; }
        public decimal SoTienConNo { get; set; }
        public DateTime NgayLap { get; set; }
        public DateTime HanTT { get; set; }
        public string TrangThaiHienThi { get; set; }

    }
}
