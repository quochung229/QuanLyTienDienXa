using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTienDienXa.DTO
{
    public class BangGiaDTO
    {
        public string MaBangGia { get; set; }
        public string TenBangGia { get; set; }
        public string MucDichSD { get; set; }
        public string KieuTinhGia { get; set; }
        public DateTime NgayApDung { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public bool TrangThai { get; set; }

    }
}
