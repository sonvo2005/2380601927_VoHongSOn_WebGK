using System.ComponentModel.DataAnnotations;

namespace _2380601927_VoHongSOn.Models
{
    public class DangKy
    {
        [Key]
        public int MaDK { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgayDK { get; set; }

        public string MaSV { get; set; }
        public SinhVien SinhVien { get; set; }

        public ICollection<ChiTietDangKy> ChiTietDangKys { get; set; }
    }
}
