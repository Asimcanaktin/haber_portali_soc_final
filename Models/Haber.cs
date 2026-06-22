using System;

namespace HaberSitesi.Models
{
    public class Haber
    {
        public int Id { get; set; }
        public string Baslik { get; set; }
        public string Ozet { get; set; }
        public string Icerik { get; set; } 
        public string ResimGorseli { get; set; }
        public DateTime EklenmeTarihi { get; set; } = DateTime.Now;

        public int KategoriId { get; set; }
        public Kategori Kategori { get; set; }

        public List<Yorum> Yorumlar { get; set; }
    }
}