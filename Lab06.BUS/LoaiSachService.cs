using Lab06.DAL;
using System.Collections.Generic;
using System.Linq;

namespace Lab06.BUS
{
    public class LoaiSachService
    {
        Lab06Context db = new Lab06Context();

        public List<LoaiSaches> GetAll()
        {
            return db.LoaiSaches.ToList();
        }
    }
}