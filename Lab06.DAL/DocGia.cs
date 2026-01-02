using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lab06.DAL
{
    [Table("DocGia")]
    public class DocGia
    {
        [Key]
        [StringLength(10)]
        public string MaDG { get; set; }

        [Required]
        [StringLength(100)]
        public string TenDG { get; set; }

        public virtual ICollection<PhieuMuon> PhieuMuons { get; set; }
    }
}
