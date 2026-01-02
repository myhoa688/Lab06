using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab06.GUI
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Set Initializer
            System.Data.Entity.Database.SetInitializer(new Lab06.DAL.DbInitializer());
            
            // Force seed if empty or missing specific data
            using (var context = new Lab06.DAL.Lab06Context())
            {
                // CLEANUP OLD DATA
                var oldBooks = context.Saches.Where(s => s.MaSach.StartsWith("S")).ToList();
                if (oldBooks.Any())
                {
                    context.Saches.RemoveRange(oldBooks);
                    context.SaveChanges();
                }

                var oldCatsNames = new List<string> { "Công Nghệ Thông Tin", "Kinh Tế", "Văn Học" };
                var oldCats = context.LoaiSaches.Where(c => oldCatsNames.Contains(c.TenLoai)).ToList();
                if (oldCats.Any())
                {
                    context.LoaiSaches.RemoveRange(oldCats);
                    context.SaveChanges();
                }

                // Seed Categories
                var categories = new List<Lab06.DAL.LoaiSaches>
                {
                    new Lab06.DAL.LoaiSaches { MaLoai = 1, TenLoai = "Khoa Học" },
                    new Lab06.DAL.LoaiSaches { MaLoai = 2, TenLoai = "Đời sống" },
                    new Lab06.DAL.LoaiSaches { MaLoai = 3, TenLoai = "Y học" }
                };
                
                foreach (var c in categories) {
                    // Start Identity Insert logic or simple check
                    var existByName = context.LoaiSaches.FirstOrDefault(p => p.TenLoai == c.TenLoai);
                    if (existByName == null) 
                    {
                         // If we want to force ID 1, 2, 3, we depend on Identity being compliant or empty table. 
                         // For now, Name matching is key.
                         context.LoaiSaches.Add(c);
                    }
                }
                context.SaveChanges();

                // Seed Books
                var books = new List<Lab06.DAL.Saches>
                {
                    new Lab06.DAL.Saches { MaSach = "KH0001", TenSach = "Khám phá sự sống", NamXB = 2018, MaLoai = 1 },
                    new Lab06.DAL.Saches { MaSach = "KH0002", TenSach = "Hải dương học", NamXB = 2018, MaLoai = 1 },
                    new Lab06.DAL.Saches { MaSach = "KH0003", TenSach = "Vật lý vui", NamXB = 2021, MaLoai = 1 },
                    new Lab06.DAL.Saches { MaSach = "KH0004", TenSach = "Thiên văn học cơ bản", NamXB = 2019, MaLoai = 1 },
                    new Lab06.DAL.Saches { MaSach = "DS0001", TenSach = "Kỹ năng sống", NamXB = 2022, MaLoai = 2 },
                    new Lab06.DAL.Saches { MaSach = "DS0002", TenSach = "Nấu ăn ngon", NamXB = 2023, MaLoai = 2 },
                    new Lab06.DAL.Saches { MaSach = "DS0003", TenSach = "Trồng cây sân thượng", NamXB = 2021, MaLoai = 2 },
                    new Lab06.DAL.Saches { MaSach = "YH0001", TenSach = "Chuẩn đoán và điều trị", NamXB = 2020, MaLoai = 3 },
                    new Lab06.DAL.Saches { MaSach = "YH0002", TenSach = "Sơ cứu ban đầu", NamXB = 2019, MaLoai = 3 },
                    new Lab06.DAL.Saches { MaSach = "YH0003", TenSach = "Dinh dưỡng hợp lý", NamXB = 2024, MaLoai = 3 }
                };

                foreach (var b in books)
                {
                    if (context.Saches.Find(b.MaSach) == null)
                    {
                        var cat = context.LoaiSaches.FirstOrDefault(c => c.MaLoai == b.MaLoai);
                        // Fallback if ID mismatch due to Identity
                        if (cat == null)
                        {
                             // Map by name roughly or take first/second/third
                             if (b.MaLoai == 1) cat = context.LoaiSaches.FirstOrDefault(c => c.TenLoai == "Khoa Học");
                             if (b.MaLoai == 2) cat = context.LoaiSaches.FirstOrDefault(c => c.TenLoai == "Đời sống");
                             if (b.MaLoai == 3) cat = context.LoaiSaches.FirstOrDefault(c => c.TenLoai == "Y học");
                             
                             if (cat != null) b.MaLoai = cat.MaLoai;
                        }

                        if (cat != null) 
                        {
                            context.Saches.Add(b);
                        }
                    }
                }
                context.SaveChanges();
            }

            Application.Run(new FrmMain());
        }
    }
}
