using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.DTO
{
    public class ThanhToanDTO
    {
        public int MaThanhToan { get; set; }
        public string MaHoaDon { get; set; }
        public string MaNV { get; set; }
        public decimal SoTien { get; set; }
        public DateTime NgayTT { get; set; }
        public string HinhThucTT { get; set; }
        public string TrangThai { get; set; }

    }
}
