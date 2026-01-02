using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab06.DAL
{
    [Table("ChiTietPhieuMuon")]
    public class ChiTietPhieuMuon
    {
        [Key]
        [Column(Order = 1)]
        public int MaPM { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(6)]
        public string MaSach { get; set; }

        public DateTime? NgayTra { get; set; }

        [StringLength(200)]
        public string GhiChu { get; set; }

        [ForeignKey("MaPM")]
        public virtual PhieuMuon PhieuMuon { get; set; }

        [ForeignKey("MaSach")]
        public virtual Saches Sach { get; set; }
    }
}
