using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab06.DAL
{
    [Table("PhieuMuon")]
    public class PhieuMuon
    {
        [Key]
        public int MaPM { get; set; }

        [Required]
        [StringLength(10)]
        public string MaDG { get; set; }

        public DateTime NgayMuon { get; set; }

        [ForeignKey("MaDG")]
        public virtual DocGia DocGia { get; set; }

        public virtual ICollection<ChiTietPhieuMuon> ChiTietPhieuMuons { get; set; }
    }
}
