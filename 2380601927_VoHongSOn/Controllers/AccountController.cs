using Microsoft.AspNetCore.Mvc;
using _2380601927_VoHongSOn.Models;

namespace _2380601927_VoHongSOn.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string MaSV)
        {
            if (string.IsNullOrEmpty(MaSV))
            {
                ViewBag.Error = "Vui lòng nhập mã sinh viên!";
                return View();
            }

            var sv = _context.SinhViens.FirstOrDefault(x => x.MaSV == MaSV);

            if (sv != null)
            {
                HttpContext.Session.SetString("User", sv.MaSV);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Mã sinh viên không tồn tại!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}