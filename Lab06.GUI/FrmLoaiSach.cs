using Lab06.BUS;
using Lab06.DAL;
using System;
using System.Windows.Forms;

namespace Lab06.GUI
{
    public partial class FrmLoaiSach : Form
    {
        LoaiSachService service = new LoaiSachService();
        Lab06Context db = new Lab06Context(); // Or use Service for everything if possible, but Service currently only has GetAll.

        public FrmLoaiSach()
        {
            InitializeComponent();
        }

        private void FrmLoaiSach_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvLoai.DataSource = service.GetAll();
        }

        private void dgvLoai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaLoai.Text = dgvLoai.Rows[e.RowIndex].Cells["MaLoai"].Value.ToString();
                txtTenLoai.Text = dgvLoai.Rows[e.RowIndex].Cells["TenLoai"].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text)) return;
            
            // Assuming MaLoai is Identity (Auto-increment) or Manual? 
            // In CSDL check usually Int Identity. Inspecting LoaiSaches.cs: [Key] public int MaLoai.
            // If EF Code First default int key is Identity.
            
            LoaiSaches l = new LoaiSaches()
            {
                TenLoai = txtTenLoai.Text
            };
            db.LoaiSaches.Add(l);
            db.SaveChanges();
            LoadData();
            MessageBox.Show("Thêm thành công!");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLoai.Text)) return;
            int id = int.Parse(txtMaLoai.Text);
            var l = db.LoaiSaches.Find(id);
            if (l != null)
            {
                l.TenLoai = txtTenLoai.Text;
                db.SaveChanges();
                LoadData();
                MessageBox.Show("Sửa thành công!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaLoai.Text)) return;
            int id = int.Parse(txtMaLoai.Text);
            var l = db.LoaiSaches.Find(id);
            if (l != null)
            {
                // Check dependency?
                if (l.Saches != null && l.Saches.Count > 0)
                {
                     MessageBox.Show("Không thể xóa loại sách đang có sách!");
                     return;
                }
                
                db.LoaiSaches.Remove(l);
                db.SaveChanges();
                LoadData();
                MessageBox.Show("Xóa thành công!");
            }
        }
    }
}
