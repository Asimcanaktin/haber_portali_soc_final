using System;

namespace HaberSitesi.Models
{
    public class GuvenlikLog
    {
        public int Id { get; set; }
        public string IPAdresi { get; set; }
        public string SaldiriTipi { get; set; }
        public string Detay { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}