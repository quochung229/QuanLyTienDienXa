using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.DTO
{
    public class HopDongDienDTO
    {
        public string MaHD { get; set; }
        public string MaKH { get; set; }
        public DateTime NgayKy { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public string DiaDiem { get; set; }
        public string MucDichSD { get; set; }
        public string CapDienAp { get; set; }
        public int SoHoDungChung { get; set; }
        public string HinhThucTT { get; set; }
        public string TrangThai { get; set; }
        public string MaSoThue { get; set; }
    }
}
