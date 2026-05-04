using Microsoft.EntityFrameworkCore;
using OpenEMR.Models;
using System;

namespace OpenEMR.Data
{
    public class AppDbContext : DbContext
    {
        // "Patients" isminde bir tablo oluşturulacağını belirtiyoruz
        public DbSet<Patient> Patients { get; set; }

        // Veritabanı dosyasının nerede ve hangi türde olacağını söylüyoruz
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Proje klasöründe "openemr.db" isimli bir SQLite dosyası oluşturur
            optionsBuilder.UseSqlite("Data Source=openemr.db");
        }
    }
}
