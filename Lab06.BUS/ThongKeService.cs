using Lab06.DAL;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace Lab06.BUS
{
    public class ThongKeViewModel
    {
        public string TenLoai { get; set; }
        public int SoLuong { get; set; }
    }

    public class DashboardMetrics
    {
        public int TotalBooks { get; set; }
        public string TopCategory { get; set; }
        public int NewestYear { get; set; }
    }

    public class ThongKeService
    {
        Lab06Context db = new Lab06Context();

        public List<ThongKeViewModel> GetBooksPerCategory()
        {
            return db.Saches
                .GroupBy(s => s.LoaiSach.TenLoai)
                .Select(g => new ThongKeViewModel
                { 
                    TenLoai = g.Key, 
                    SoLuong = g.Count() 
                })
                .ToList();
        }

        public DashboardMetrics GetSummary()
        {
            var total = db.Saches.Count();
            if (total == 0) return new DashboardMetrics { TotalBooks = 0, TopCategory = "N/A", NewestYear = 0 };

            var maxYear = db.Saches.Max(s => s.NamXB);
            
            var topCatGroup = db.Saches
                                .GroupBy(s => s.LoaiSach.TenLoai)
                                .OrderByDescending(g => g.Count())
                                .FirstOrDefault();
            
            var topCat = topCatGroup != null ? topCatGroup.Key : "N/A";

            return new DashboardMetrics
            {
                TotalBooks = total,
                TopCategory = topCat,
                NewestYear = maxYear
            };
        }

        public List<dynamic> GetAll()
        {
             return db.Saches
                .Include(s => s.LoaiSach)
                .Select(s => new
                {
                    s.MaSach,
                    s.TenSach,
                    s.NamXB,
                    TenLoai = s.LoaiSach.TenLoai,
                    s.HinhAnh
                })
                .ToList<dynamic>();
        }
    }
}
