using System;
using System.Windows.Forms;

namespace Lab06.GUI
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // Bật chế độ MDI (Form cha)
            this.IsMdiContainer = true;
        }

        private void mnuQuanLySach_Click(object sender, EventArgs e)
        {
            // Mở form Quản lý sách trong MDI
            FrmQuanLySach f = new FrmQuanLySach();
            f.MdiParent = this;
            f.Show();
        }

        private void mnuQuanLyLoai_Click(object sender, EventArgs e)
        {
            FrmLoaiSach f = new FrmLoaiSach();
            f.MdiParent = this;
            f.Show();
        }

        private void mnuQuanLyMuonTra_Click(object sender, EventArgs e)
        {
            FrmMuonTra f = new FrmMuonTra();
            f.MdiParent = this;
            f.Show();
        }

        private void mnuThongKe_Click(object sender, EventArgs e)
        {
            // Mở form Thống kê trong MDI
            FrmThongKe f = new FrmThongKe();
            f.MdiParent = this;
            f.Show();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
