using OpenEMR.Data;
using OpenEMR.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace OpenEMR.Business
{
    public class PatientManager
    {
        // Veritabanı bağlantı nesnemiz
        private AppDbContext _context = new AppDbContext();

        // 1. İşlev: Yeni Hasta Kaydı (OpenEMR Add Patient Modülü)
        public void RegisterPatient(Patient patient)
        {
            try
            {
                // Basit bir iş kuralı: İsim veya Soyisim boş olamaz
                if (string.IsNullOrWhiteSpace(patient.FirstName) || string.IsNullOrWhiteSpace(patient.LastName))
                {
                    Console.WriteLine("\n[HATA]: Hasta adı ve soyadı boş bırakılamaz!");
                    return;
                }

                _context.Patients.Add(patient); // Belleğe ekle
                _context.SaveChanges();         // Veritabanına yaz
                Console.WriteLine("\n[SİSTEM]: Hasta başarıyla OpenEMR veritabanına kaydedildi.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[HATA]: Kayıt sırasında bir sorun oluştu: {ex.Message}");
            }
        }

        // 2. İşlev: Hasta Listeleme ve Arama (OpenEMR Patient Finder Modülü)
        public List<Patient> GetAllPatients()
        {
            // Veritabanındaki tüm hastaları liste olarak döner
            return _context.Patients.ToList();
        }

        // İstersen daha sonra buraya "İsme göre ara" gibi fonksiyonlar da ekleyebiliriz.
    }
}
