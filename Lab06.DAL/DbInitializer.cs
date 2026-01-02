using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Lab06.DAL
{
    public class DbInitializer : DropCreateDatabaseIfModelChanges<Lab06Context>
    {
        protected override void Seed(Lab06Context context)
        {
            // Init Categories
            // Seed Readers
            var readers = new List<DocGia>
            {
                new DocGia { MaDG = "DG001", TenDG = "Nguyễn Văn A" },
                new DocGia { MaDG = "DG002", TenDG = "Trần Thị B" },
                new DocGia { MaDG = "DG003", TenDG = "Lê Văn C" }
            };
            foreach (var r in readers)
            {
                 if (context.DocGias.Find(r.MaDG) == null) context.DocGias.Add(r);
            }
            context.SaveChanges();

            var categories = new List<LoaiSaches>
            {
                new LoaiSaches { MaLoai = 1, TenLoai = "Khoa Học" },
                new LoaiSaches { MaLoai = 2, TenLoai = "Đời sống" },
                new LoaiSaches { MaLoai = 3, TenLoai = "Y học" }
            };
            
            // Fix: Check before Add to avoid duplicates if DB exists but empty tables? 
            // Actually CreateDatabaseIfNotExists runs only if DB missing.
            // But if we use DropCreateDatabaseAlways it's cleaner for dev.
            // For now, simple Add is fine if DB is fresh.
            categories.ForEach(c => context.LoaiSaches.Add(c));
            context.SaveChanges();

            // Init Books
            var books = new List<Saches>
            {
                new Saches { MaSach = "KH0001", TenSach = "Khám phá sự sống", NamXB = 2018, MaLoai = 1 },
                new Saches { MaSach = "KH0002", TenSach = "Hải dương học", NamXB = 2018, MaLoai = 1 },
                new Saches { MaSach = "YH0001", TenSach = "Chuẩn đoán và điều trị", NamXB = 2020, MaLoai = 3 }
            };

            books.ForEach(b => context.Saches.Add(b));
            context.SaveChanges();
        }
    }
}
