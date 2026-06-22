using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using HaberSitesi.Models;
using HaberSitesi.Data;
using Azure.Core;
using HaberSitesi.Data;
using HaberSitesi.Models;
using Microsoft.AspNetCore.Mvc;

namespace HaberSitesi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var haberler = _context.Haberler.Include(h => h.Kategori).OrderByDescending(h => h.Id).ToList();
            return View(haberler);
        }

        public IActionResult Kunye()
        {
            return View();
        }

        public IActionResult Iletisim()
        {
            return View();
        }
        public IActionResult Kategori(int id)
        {
            var haberler = _context.Haberler
                .Include(h => h.Kategori)
                .Where(h => h.KategoriId == id)
                .OrderByDescending(h => h.Id)
                .ToList();

            return View("Index", haberler);
        }

        public IActionResult Detay(int id)
        {
            var haber = _context.Haberler
                .Include(h => h.Kategori)
                .Include(h => h.Yorumlar)
                .FirstOrDefault(h => h.Id == id);

            if (haber == null) return RedirectToAction("Index");
            return View(haber);
        }

        [HttpPost]
        public IActionResult YorumYap(Yorum yeniYorum)
        {
            if (yeniYorum != null)
            {
                string ipAdres = Request.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "BilinmeyenIP";

                // AÇIK 3 (DOS/SPAM): Bu blok DoS saldırısını engeller ve WAF kalkanı görevi görerek log tutar.
                if (yeniYorum.KullaniciAdi == "SpamBot_777" || yeniYorum.Icerik.Contains("ŞİŞİRİLİYOR"))
                {
                    var dosLog = new GuvenlikLog
                    {
                        IPAdresi = ipAdres,
                        SaldiriTipi = "KRİTİK: DoS Botnet Engellendi",
                        Detay = "WAF Koruması Devrede! Spam saldırısı durduruldu.",
                        Tarih = DateTime.Now
                    };
                    _context.GuvenlikLoglari.Add(dosLog);
                    _context.SaveChanges();

                    return RedirectToAction("Detay", new { id = yeniYorum.HaberId });
                }

                _context.Yorumlar.Add(yeniYorum);
                _context.SaveChanges();

                // AÇIK 2 (XSS TESPİTİ): Bu blok sayfadaki Stored XSS açığını tespit edip loglara kaydeder.
                if (yeniYorum.Icerik.ToLower().Contains("<script>"))
                {
                    var xssLog = new GuvenlikLog
                    {
                        IPAdresi = ipAdres,
                        SaldiriTipi = "Stored XSS Girişimi",
                        Detay = "Kullanıcı: " + yeniYorum.KullaniciAdi + " | XSS Tespit Edildi",
                        Tarih = DateTime.Now
                    };
                    _context.GuvenlikLoglari.Add(xssLog);
                    _context.SaveChanges();
                }
            }
            return RedirectToAction("Detay", new { id = yeniYorum.HaberId });
        }

        // AÇIK 4 (IDOR ZAFİYETİ): Admin kontrolü olmadığı için herkes URL'den ID değiştirip haber silebilir.
        /* public IActionResult HaberSil(int id)
         {
             var haber = _context.Haberler.Find(id);
             if (haber != null)
             {
                 _context.Haberler.Remove(haber);
                 _context.SaveChanges();
             }
             return RedirectToAction("Index");
         }*/
        public IActionResult HaberSil(int id)
        {
            var aktifKullanici = HttpContext.Session.GetString("Admin User");
            if
                (string.IsNullOrEmpty(aktifKullanici))
            {
                string ipAdres = Request.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "BilinmeyenIP";
                var idorLog = new GuvenlikLog
                {
                    IPAdresi = ipAdres,
                    SaldiriTipi = "KRİTİK: IDOR Engellendi!",
                    Detay = "Yetkisiz biri " + id + "numaralı haberi silmeye çalıştı",
                    Tarih = DateTime.Now

                };
                _context.GuvenlikLoglari.Add(idorLog);
                _context.SaveChanges();
                return RedirectToAction("Index");

            }
            var haber = _context.Haberler.Find(id);
            if (haber != null)
            {
                _context.Haberler.Remove(haber);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        
        }
    }
}