namespace Lab06.GUI
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanLy;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanLySach;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanLyLoai;
        private System.Windows.Forms.ToolStripMenuItem mnuQuanLyMuonTra;
        private System.Windows.Forms.ToolStripMenuItem mnuThongKe;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuanLy = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuanLySach = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuanLyLoai = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuQuanLyMuonTra = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuQuanLy,
            this.mnuThongKe});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mnuQuanLy
            // 
            this.mnuQuanLy.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuQuanLySach,
            this.mnuQuanLyLoai,
            this.mnuQuanLyMuonTra});
            this.mnuQuanLy.Name = "mnuQuanLy";
            this.mnuQuanLy.Size = new System.Drawing.Size(73, 24);
            this.mnuQuanLy.Text = "Quản lý";
            // 
            // mnuQuanLySach
            // 
            this.mnuQuanLySach.Name = "mnuQuanLySach";
            this.mnuQuanLySach.Size = new System.Drawing.Size(224, 26);
            this.mnuQuanLySach.Text = "Quản lý Sách";
            this.mnuQuanLySach.Click += new System.EventHandler(this.mnuQuanLySach_Click);
            // 
            // mnuQuanLyLoai
            // 
            this.mnuQuanLyLoai.Name = "mnuQuanLyLoai";
            this.mnuQuanLyLoai.Size = new System.Drawing.Size(224, 26);
            this.mnuQuanLyLoai.Text = "Quản lý Loại Sách";
            this.mnuQuanLyLoai.Click += new System.EventHandler(this.mnuQuanLyLoai_Click);
            // 
            // mnuQuanLyMuonTra
            // 
            this.mnuQuanLyMuonTra.Name = "mnuQuanLyMuonTra";
            this.mnuQuanLyMuonTra.Size = new System.Drawing.Size(224, 26);
            this.mnuQuanLyMuonTra.Text = "Quản lý Mượn Trả";
            this.mnuQuanLyMuonTra.Click += new System.EventHandler(this.mnuQuanLyMuonTra_Click);

            // 
            // mnuThongKe
            // 
            this.mnuThongKe.Name = "mnuThongKe";
            this.mnuThongKe.Size = new System.Drawing.Size(69, 20);
            this.mnuThongKe.Text = "Thống kê";
            this.mnuThongKe.Click += new System.EventHandler(this.mnuThongKe_Click);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(50, 20);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(997, 569);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LAB06 - Quản Lý Sách";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
