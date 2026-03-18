using System.ComponentModel.DataAnnotations;

namespace _2380601927_VoHongSOn.Models
{
    public class HocPhan
    {
        [Key]
        [StringLength(6)]
        public string MaHP { get; set; }

        public string TenHP { get; set; }

        public int SoTinChi { get; set; }

        public int SoLuong { get; set; } // thêm mới

        public ICollection<ChiTietDangKy> ChiTietDangKys { get; set; }
    }
}
