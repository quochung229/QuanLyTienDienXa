using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.DTO
{
    public class BacGiaDienDTO
    {
        public string MaBacGia { get; set; }
        public string MaBangGia { get; set; }

        public int? Bac { get; set; }
        public int? TuKWh { get; set; }
        public int? DenKWh { get; set; }

        public string CapDienAp { get; set; }
        public string KhungGio { get; set; }

        public decimal DonGia { get; set; }
        public bool TrangThai { get; set; }

    }
}
