using OpenEMR.Business;
using OpenEMR.Models;
using OpenEMR.Data;
using System;

namespace OpenEMR
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            // 1. ADIM: Veritabanını oluştur
            using (AppDbContext db = new AppDbContext())
            {
                db.Database.EnsureCreated();
            }

            PatientManager manager = new PatientManager();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("   OPENEMR - HASTA YÖNETİM MODÜLÜ       ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Yeni Hasta Kaydı (Add Patient)");
                Console.WriteLine("2. Hasta Finder / Listeleme (Search)");
                Console.WriteLine("3. Çıkış");
                Console.Write("\nSeçiminiz: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.WriteLine("\n--- YENİ HASTA BİLGİLERİ ---");
                    Patient p = new Patient();
                    Console.Write("Ad: "); p.FirstName = Console.ReadLine();
                    Console.Write("Soyad: "); p.LastName = Console.ReadLine();
                    Console.Write("Cinsiyet (M/F): "); p.Gender = Console.ReadLine();
                    Console.Write("Telefon: "); p.PhoneNumber = Console.ReadLine();
                    Console.Write("Doğum Tarihi (YYYY-AA-GG): ");
                    if (DateTime.TryParse(Console.ReadLine(), out DateTime dob)) p.BirthDate = dob;

                    manager.RegisterPatient(p);
                    Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                    Console.ReadKey();
                }
                else if (choice == "2")
                {
                    var list = manager.GetAllPatients();
                    Console.WriteLine("\n--- KAYITLI HASTALAR ---");
                    foreach (var item in list)
                    {
                        Console.WriteLine($"{item.Id} | {item.FirstName} {item.LastName} | {item.PhoneNumber}");
                    }
                    Console.WriteLine("\nDevam etmek için bir tuşa basın...");
                    Console.ReadKey();
                }
                else if (choice == "3") break;
            }
        }
    }
}
