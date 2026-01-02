using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Lab06.DAL
{
    public class LoaiSaches
    {
        [Key]
        public int MaLoai { get; set; }
        public string TenLoai { get; set; }

        public virtual ICollection<Saches> Saches { get; set; }
    }
}
