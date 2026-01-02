using Lab06.DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;

namespace Lab06.BUS
{
    public class MuonTraService
    {
        Lab06Context db = new Lab06Context();

        public List<DocGia> GetAllDocGia()
        {
            return db.DocGias.ToList();
        }

        public List<Saches> GetAvailableBooks()
        {
            // Books are available if they are NOT in any ChiTietPhieuMuon where NgayTra is NULL
            // Subquery logic
            var borrowedBookIds = db.ChiTietPhieuMuons
                                    .Where(ct => ct.NgayTra == null)
                                    .Select(ct => ct.MaSach)
                                    .ToList();

            return db.Saches.Where(s => !borrowedBookIds.Contains(s.MaSach)).ToList();
        }

        public bool MuonSach(string maDG, List<string> maSachList)
        {
            if (string.IsNullOrEmpty(maDG) || maSachList == null || !maSachList.Any()) return false;

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {
                    PhieuMuon pm = new PhieuMuon
                    {
                        MaDG = maDG,
                        NgayMuon = DateTime.Now
                    };
                    db.PhieuMuons.Add(pm);
                    db.SaveChanges(); // Get ID

                    foreach (var maSach in maSachList)
                    {
                        ChiTietPhieuMuon ct = new ChiTietPhieuMuon
                        {
                            MaPM = pm.MaPM,
                            MaSach = maSach,
                            NgayTra = null // Creating loan, not returned
                        };
                        db.ChiTietPhieuMuons.Add(ct);
                    }
                    db.SaveChanges();
                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    return false;
                }
            }
        }

        public List<dynamic> GetBooksBorrowedBy(string maDG)
        {
            // Books borrowed by Reader that have NOT been returned
            return db.ChiTietPhieuMuons
                     .Where(ct => ct.PhieuMuon.MaDG == maDG && ct.NgayTra == null)
                     .Select(ct => new 
                     {
                         ct.MaPM,
                         ct.MaSach,
                         ct.Sach.TenSach,
                         ct.PhieuMuon.NgayMuon
                     })
                     .ToList<dynamic>();
        }

        public bool TraSach(int maPM, string maSach)
        {
            var ct = db.ChiTietPhieuMuons.FirstOrDefault(c => c.MaPM == maPM && c.MaSach == maSach);
            if (ct != null)
            {
                ct.NgayTra = DateTime.Now;
                db.SaveChanges();
                return true;
            }
            return false;
        }
    }
}
