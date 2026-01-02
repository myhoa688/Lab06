using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab06.DAL
{
    public class Saches
    {
        [Key]
        [StringLength(6)]
        public string MaSach { get; set; }

        public string TenSach { get; set; }
        public int NamXB { get; set; }

        public int MaLoai { get; set; }
        public string HinhAnh { get; set; }

        [ForeignKey("MaLoai")]
        public virtual LoaiSaches LoaiSach { get; set; }
    }
}
