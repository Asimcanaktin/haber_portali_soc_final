using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HaberSitesi.Data;
using HaberSitesi.Models;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

namespace HaberSitesi.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public AdminController(ApplicationDbContext context, IWebHostEnvironment hostingEnvironment)
        {
            _context = context;
            _hostingEnvironment = hostingEnvironment;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser")))
                return RedirectToAction("HaberYonet");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password)
        {
            username = string.IsNullOrEmpty(username) ? "" : username;
            password = string.IsNullOrEmpty(password) ? "" : password;

            if (!_context.Kullanicilar.Any(u => u.KullaniciAdi == "admin"))
            {
                _context.Kullanicilar.Add(new Kullanici { KullaniciAdi = "admin", Sifre = "1234", Rol = "Admin" });
            }

            var gerekenKategoriler = new List<string> { "Gündem", "Spor", "Ekonomi", "Teknoloji" };
            foreach (var katAd in gerekenKategoriler)
            {
                if (!_context.Kategoriler.Any(k => k.KategoriAdi == katAd))
                {
                    _context.Kategoriler.Add(new Kategori { KategoriAdi = katAd });
                }
            }
            _context.SaveChanges();

            string ipAdres = Request.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Bilinmeyen IP";

            if (username.Contains("'") || username.Contains("--") || username.Contains("OR 1=1"))
            {
                var saldiriLog = new GuvenlikLog
                {
                    IPAdresi = ipAdres,
                    SaldiriTipi = "KRİTİK: SQL Injection",
                    Detay = "Zararlı Payload: " + username + " | Şifre: " + password,
                    Tarih = DateTime.Now
                };
                _context.GuvenlikLoglari.Add(saldiriLog);
                _context.SaveChanges();

                HttpContext.Session.SetString("AdminUser", "Hacker (Zafiyet)");
                return RedirectToAction("HaberYonet");
            }

            var user = _context.Kullanicilar.FirstOrDefault(u => u.KullaniciAdi == username && u.Sifre == password);
            if (user != null)
            {
                HttpContext.Session.SetString("AdminUser", user.KullaniciAdi);
                return RedirectToAction("HaberYonet");
            }

            var hataLog = new GuvenlikLog
            {
                IPAdresi = ipAdres,
                SaldiriTipi = "Uyarı: Hatalı Giriş",
                Detay = "Denenen Kullanıcı: " + username + " | Şifre: " + password,
                Tarih = DateTime.Now
            };
            _context.GuvenlikLoglari.Add(hataLog);
            _context.SaveChanges();

            ViewBag.Hata = "Kullanıcı adı veya şifre hatalı!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult HaberYonet()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser"))) return RedirectToAction("Login");
            var haberler = _context.Haberler.Include(h => h.Kategori).OrderByDescending(h => h.Id).ToList();
            return View(haberler);
        }

        [HttpGet]
        public IActionResult HaberEkle()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser"))) return RedirectToAction("Login");
            ViewBag.Kategoriler = new SelectList(_context.Kategoriler.ToList(), "Id", "KategoriAdi");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HaberEkle(Haber haber, IFormFile ResimDosyasi)
        {
            if (ResimDosyasi != null)
            {
                var izinVerilenUzantilar = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var dosyaUzanti = Path.GetExtension(ResimDosyasi.FileName).ToLower();

                if (!izinVerilenUzantilar.Contains(dosyaUzanti))
                {
                    string ipAdres = Request.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Bilinmeyen IP";

                    var saldiriLog = new GuvenlikLog
                    {
                        IPAdresi = ipAdres,
                        SaldiriTipi = "KRİTİK: Zararlı Dosya Yükleme (File Upload)",
                        Detay = "Engellenen Dosya Uzantısı: " + dosyaUzanti + " | Dosya Adı: " + ResimDosyasi.FileName,
                        Tarih = DateTime.Now
                    };

                    _context.GuvenlikLoglari.Add(saldiriLog);
                    await _context.SaveChangesAsync();

                    ViewBag.Hata = "Sistem güvenliği: Sadece resim dosyaları (.jpg, .png) yüklenebilir! Bu girişim SOC paneline raporlanmıştır.";
                    ViewBag.Kategoriler = new SelectList(_context.Kategoriler.ToList(), "Id", "KategoriAdi");
                    return View(haber);
                }

                string uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, "img");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + ResimDosyasi.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await ResimDosyasi.CopyToAsync(fileStream);
                }
                haber.ResimGorseli = "/img/" + uniqueFileName;
            }

            _context.Haberler.Add(haber);
            await _context.SaveChangesAsync();
            return RedirectToAction("HaberYonet");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult HaberSil(int id)
        {
            var haber = _context.Haberler.Find(id);
            if (haber != null) { _context.Haberler.Remove(haber); _context.SaveChanges(); }
            return RedirectToAction("HaberYonet");
        }

        public IActionResult GorevliYonet()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser"))) return RedirectToAction("Login");
            return View(_context.Kullanicilar.ToList());
        }

        [HttpGet]
        public IActionResult GorevliEkle() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GorevliEkle(Kullanici yeniKullanici)
        {
            _context.Kullanicilar.Add(yeniKullanici);
            _context.SaveChanges();
            return RedirectToAction("GorevliYonet");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GorevliSil(int id)
        {
            var user = _context.Kullanicilar.Find(id);
            if (user != null && user.KullaniciAdi != "admin") { _context.Kullanicilar.Remove(user); _context.SaveChanges(); }
            return RedirectToAction("GorevliYonet");
        }

        public IActionResult SaldiriLoglari()
        {
            if (HttpContext.Session.GetString("AdminUser") != "admin")
            {
                return RedirectToAction("YetkisizErisim");
            }

            var loglar = _context.GuvenlikLoglari.OrderByDescending(l => l.Id).ToList();
            return View(loglar);
        }

        public IActionResult YetkisizErisim()
        {
            return View();
        }
    }
}