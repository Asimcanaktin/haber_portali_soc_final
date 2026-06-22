using System;

namespace HaberSitesi.Models
{
    public class Yorum
    {
        public int Id { get; set; }
        public string KullaniciAdi { get; set; }
        public string Icerik { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
        public int HaberId { get; set; }
        public Haber Haber { get; set; }
    }
}