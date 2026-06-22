using Microsoft.EntityFrameworkCore;
using HaberSitesi.Models;
using System.Collections.Generic;

namespace HaberSitesi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Haber> Haberler { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }

        public DbSet<Yorum> Yorumlar { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<GuvenlikLog> GuvenlikLoglari { get; set; }

    }
}