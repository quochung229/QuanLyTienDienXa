using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.DTO
{
    public class CTHoaDonDTO
    {
        public int MaCTHD { get; set; }
        public string MaHoaDon { get; set; }
        public string MaBacGia { get; set; }
        public int Bac { get; set; }
        public int SoKWhTinh { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }

    }
}
