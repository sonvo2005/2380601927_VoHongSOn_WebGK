using System.ComponentModel.DataAnnotations;

namespace _2380601927_VoHongSOn.Models
{
    public class NganhHoc
    {
        [Key]
        [StringLength(4)]
        public string MaNganh { get; set; }

        public string TenNganh { get; set; }

        public ICollection<SinhVien> SinhViens { get; set; }
    }
}
