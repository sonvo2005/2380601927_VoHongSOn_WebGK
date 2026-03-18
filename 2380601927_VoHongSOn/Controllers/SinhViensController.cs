using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _2380601927_VoHongSOn.Models;

namespace _2380601927_VoHongSOn.Controllers
{
    public class SinhViensController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SinhViensController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= INDEX =================
        public async Task<IActionResult> Index()
        {
            var data = _context.SinhViens.Include(s => s.NganhHoc);
            return View(await data.ToListAsync());
        }

        // ================= DETAILS =================
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();

            var sinhVien = await _context.SinhViens
                .Include(s => s.NganhHoc)
                .FirstOrDefaultAsync(m => m.MaSV == id);

            if (sinhVien == null) return NotFound();

            return View(sinhVien);
        }

        // ================= CREATE GET =================
        public IActionResult Create()
        {
            LoadNganh();
            return View();
        }

        // ================= CREATE POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SinhVien sinhVien, IFormFile HinhFile)
        {
            // ⚠️ Fix lỗi Ngày sinh
            if (sinhVien.NgaySinh == default)
            {
                ModelState.AddModelError("NgaySinh", "Vui lòng chọn ngày sinh");
            }

            // ⚠️ Fix lỗi chưa chọn ngành
            if (string.IsNullOrEmpty(sinhVien.MaNganh))
            {
                ModelState.AddModelError("MaNganh", "Vui lòng chọn ngành");
            }

           
            if (!ModelState.IsValid)
            {
                foreach (var item in ModelState)
                {
                    foreach (var error in item.Value.Errors)
                    {
                        Console.WriteLine($"{item.Key}: {error.ErrorMessage}");
                    }
                }

                LoadNganh(sinhVien.MaNganh);
                return View(sinhVien);
            }
            // 🔥 Upload ảnh
            if (HinhFile != null && HinhFile.Length > 0)
            {
                sinhVien.Hinh = await SaveImage(HinhFile);
            }

            _context.Add(sinhVien);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ================= EDIT GET =================
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();

            var sinhVien = await _context.SinhViens.FindAsync(id);
            if (sinhVien == null) return NotFound();

            LoadNganh(sinhVien.MaNganh);
            return View(sinhVien);
        }

        // ================= EDIT POST =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, SinhVien sinhVien, IFormFile HinhFile)
        {
            if (id != sinhVien.MaSV) return NotFound();

            ModelState.Remove("Hinh"); // 🔥 tránh lỗi ảnh

            if (!ModelState.IsValid)
            {
                LoadNganh(sinhVien.MaNganh);
                return View(sinhVien);
            }

            var existing = await _context.SinhViens.FindAsync(id);
            if (existing == null) return NotFound();

            if (HinhFile != null && HinhFile.Length > 0)
            {
                existing.Hinh = await SaveImage(HinhFile);
            }

            existing.HoTen = sinhVien.HoTen;
            existing.GioiTinh = sinhVien.GioiTinh;
            existing.NgaySinh = sinhVien.NgaySinh;
            existing.MaNganh = sinhVien.MaNganh;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ================= DELETE =================
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();

            var sinhVien = await _context.SinhViens
                .Include(s => s.NganhHoc)
                .FirstOrDefaultAsync(m => m.MaSV == id);

            if (sinhVien == null) return NotFound();

            return View(sinhVien);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var sinhVien = await _context.SinhViens.FindAsync(id);

            if (sinhVien != null)
            {
                _context.SinhViens.Remove(sinhVien);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ================= SAVE IMAGE =================
        private async Task<string> SaveImage(IFormFile image)
        {
            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);

            var savePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

            using (var fileStream = new FileStream(savePath, FileMode.Create))
            {
                await image.CopyToAsync(fileStream);
            }

            return "/images/" + fileName;
        }

        // ================= LOAD NGÀNH =================
        private void LoadNganh(string selected = null)
        {
            ViewBag.MaNganh = new SelectList(_context.NganhHocs, "MaNganh", "TenNganh", selected);
        }
    }
}