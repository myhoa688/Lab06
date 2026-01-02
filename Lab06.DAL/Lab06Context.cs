using System.Data.Entity;

namespace Lab06.DAL
{
    public class Lab06Context : DbContext
    {
        public Lab06Context() : base("name=Lab06DB") { }

        public virtual DbSet<Saches> Saches { get; set; }
        public virtual DbSet<LoaiSaches> LoaiSaches { get; set; }
        public virtual DbSet<DocGia> DocGias { get; set; }
        public virtual DbSet<PhieuMuon> PhieuMuons { get; set; }
        public virtual DbSet<ChiTietPhieuMuon> ChiTietPhieuMuons { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
