using System.Collections.Generic;
using System.Reflection.Emit;

namespace HaberSitesi.Models
{
    public class Kategori
    {
        public int Id { get; set; }
        public string KategoriAdi { get; set; }

        public List<Haber> Haberler { get; set; }
    }
}