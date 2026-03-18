using _2380601927_VoHongSOn.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace _2380601927_VoHongSOn.Models
{
    public class SinhVien
    {
        [Key]
        [StringLength(10)]
        public string MaSV { get; set; }

        [Required]
        public string HoTen { get; set; }

        public string? GioiTinh { get; set; }

        [DataType(DataType.Date)]
        public DateTime NgaySinh { get; set; }

        // ❌ KHÔNG bắt buộc
        public string? Hinh { get; set; }

        [Required]
        public string MaNganh { get; set; }

        // ❌ Navigation → bỏ validate
        [ForeignKey("MaNganh")] // ⚔️ DÒNG QUYẾT ĐỊNH
        [ValidateNever]
        public NganhHoc? NganhHoc { get; set; }

        // ❌ Collection → bỏ validate
        [ValidateNever]
        public ICollection<DangKy>? DangKys { get; set; }
    }
}

