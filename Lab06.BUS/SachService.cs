using Lab06.DAL;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Lab06.BUS
{
    public class SachService
    {
        Lab06Context db = new Lab06Context();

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

        public void Add(Saches s)
        {
            db.Saches.Add(s);
            db.SaveChanges();
        }

        public void Update(Saches s)
        {
            var existing = db.Saches.Find(s.MaSach);
            if (existing != null)
            {
                db.Entry(existing).CurrentValues.SetValues(s);
                db.SaveChanges();
            }
        }

        public void Delete(string ma)
        {
            var s = db.Saches.Find(ma);
            if (s != null)
            {
                db.Saches.Remove(s);
                db.SaveChanges();
            }
        }

        public Saches GetById(string ma)
        {
            return db.Saches.FirstOrDefault(s => s.MaSach == ma);
        }

        public List<Saches> Search(string key)
        {
            return db.Saches
                .Where(s =>
                    s.MaSach.Contains(key) ||
                    s.TenSach.Contains(key) ||
                    s.NamXB.ToString().Contains(key))
                .ToList();
        }
    }
}
