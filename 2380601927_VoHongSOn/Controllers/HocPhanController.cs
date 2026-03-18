using _2380601927_VoHongSOn.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Http;

namespace _2380601927_VoHongSOn.Controllers
{
    public class HocPhanController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HocPhanController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================================
        // CÂU 3: HIỂN THỊ DANH SÁCH & ĐĂNG KÝ VÀO GIỎ HÀNG
        // ==========================================================

        public async Task<IActionResult> Index()
        {
            var model = await _context.HocPhans.ToListAsync();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DangKy(string maHP)
        {
            var user = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(user)) return RedirectToAction("Login", "Account");

            var hp = await _context.HocPhans.FindAsync(maHP);
            if (hp == null)
            {
                TempData["Error"] = "Học phần không tồn tại!";
                return RedirectToAction("Index");
            }

            var sessionData = HttpContext.Session.GetString("Cart");
            List<CartItem> cart = string.IsNullOrEmpty(sessionData)
                ? new List<CartItem>()
                : JsonConvert.DeserializeObject<List<CartItem>>(sessionData);

            if (cart.Any(x => x.MaHP == maHP))
            {
                TempData["Error"] = "Bạn đã chọn môn này rồi!";
                return RedirectToAction("Index");
            }

            cart.Add(new CartItem { MaHP = hp.MaHP, TenHP = hp.TenHP, SoTinChi = hp.SoTinChi });
            HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));

            TempData["Success"] = $"Đã thêm môn {hp.TenHP} vào danh sách.";
            return RedirectToAction("Index");
        }

        // ==========================================================
        // CÂU 4: TRANG HIỂN THỊ & XÓA ĐĂNG KÝ
        // ==========================================================

        public IActionResult GioHang()
        {
            var sessionData = HttpContext.Session.GetString("Cart");
            List<CartItem> cart = new List<CartItem>();
            if (!string.IsNullOrEmpty(sessionData))
                cart = JsonConvert.DeserializeObject<List<CartItem>>(sessionData);

            return View(cart);
        }

        // Xóa từng học phần
        public IActionResult RemoveFromCart(string maHP)
        {
            var sessionData = HttpContext.Session.GetString("Cart");
            if (!string.IsNullOrEmpty(sessionData))
            {
                var cart = JsonConvert.DeserializeObject<List<CartItem>>(sessionData);
                var item = cart.FirstOrDefault(x => x.MaHP == maHP);
                if (item != null)
                {
                    cart.Remove(item);
                    HttpContext.Session.SetString("Cart", JsonConvert.SerializeObject(cart));
                    TempData["Success"] = "Đã xóa học phần khỏi danh sách.";
                }
            }
            return RedirectToAction("GioHang");
        }

        // Xóa toàn bộ danh sách (Nút Xóa đăng ký)
        public IActionResult DeleteCart()
        {
            HttpContext.Session.Remove("Cart");
            TempData["Success"] = "Đã xóa toàn bộ danh sách học phần.";
            return RedirectToAction("GioHang");
        }

        // ==========================================================
        // CÂU 5: LƯU THÔNG TIN ĐĂNG KÝ VÀO DATABASE
        // ==========================================================

        [HttpPost]
        public async Task<IActionResult> XacNhanDangKy()
        {
            var maSV = HttpContext.Session.GetString("User");
            var sessionData = HttpContext.Session.GetString("Cart");

            if (string.IsNullOrEmpty(maSV)) return RedirectToAction("Login", "Account");
            if (string.IsNullOrEmpty(sessionData)) return RedirectToAction("Index");

            var cart = JsonConvert.DeserializeObject<List<CartItem>>(sessionData);

            try
            {
                // 1. Lưu thông tin vào bảng DangKy
                var dk = new DangKy
                {
                    MaSV = maSV,
                    NgayDK = DateTime.Now
                };
                _context.DangKys.Add(dk);
                await _context.SaveChangesAsync(); // Lưu để lấy MaDK tự tăng

                // 2. Lưu chi tiết từng học phần vào bảng ChiTietDangKy
                foreach (var item in cart)
                {
                    var ct = new ChiTietDangKy
                    {
                        MaDK = dk.MaDK, // Lấy từ object dk vừa save thành công
                        MaHP = item.MaHP
                    };
                    _context.ChiTietDangKys.Add(ct);
                }
                await _context.SaveChangesAsync();

                // 3. Xóa giỏ hàng Session sau khi lưu xong
                HttpContext.Session.Remove("Cart");

                TempData["Success"] = "Đăng ký học phần thành công vào hệ thống!";
                return RedirectToAction("GioHang");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi lưu đăng ký: " + ex.Message;
                return RedirectToAction("GioHang");
            }
        }
    }
}