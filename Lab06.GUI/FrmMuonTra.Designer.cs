namespace Lab06.GUI
{
    partial class FrmMuonTra
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TabControl tabMain;
        
        // TAB 1: MUON SACH
        private System.Windows.Forms.TabPage tabMuon;
        private System.Windows.Forms.Label lblDG_Muon;
        private System.Windows.Forms.ComboBox cboDocGia_Muon;
        private System.Windows.Forms.Label lblSach_Muon;
        private System.Windows.Forms.DataGridView dgvSachKhaDung;
        private System.Windows.Forms.Button btnChonSach;
        private System.Windows.Forms.ListBox lstSachChon;
        private System.Windows.Forms.Button btnXoaSachChon;
        private System.Windows.Forms.Button btnXacNhanMuon;

        // TAB 2: TRA SACH
        private System.Windows.Forms.TabPage tabTra;
        private System.Windows.Forms.Label lblDG_Tra;
        private System.Windows.Forms.ComboBox cboDocGia_Tra;
        private System.Windows.Forms.DataGridView dgvSachDangMuon;
        private System.Windows.Forms.Button btnTraSach;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabMuon = new System.Windows.Forms.TabPage();
            this.tabTra = new System.Windows.Forms.TabPage();

            // Setup Tab 1
            this.lblDG_Muon = new System.Windows.Forms.Label();
            this.cboDocGia_Muon = new System.Windows.Forms.ComboBox();
            this.lblSach_Muon = new System.Windows.Forms.Label();
            this.dgvSachKhaDung = new System.Windows.Forms.DataGridView();
            this.btnChonSach = new System.Windows.Forms.Button();
            this.lstSachChon = new System.Windows.Forms.ListBox();
            this.btnXoaSachChon = new System.Windows.Forms.Button();
            this.btnXacNhanMuon = new System.Windows.Forms.Button();

            // Setup Tab 2
            this.lblDG_Tra = new System.Windows.Forms.Label();
            this.cboDocGia_Tra = new System.Windows.Forms.ComboBox();
            this.dgvSachDangMuon = new System.Windows.Forms.DataGridView();
            this.btnTraSach = new System.Windows.Forms.Button();

            // Layout Tab Muon
            this.tabMuon.Text = "Cho Mượn Sách";
            this.tabMuon.Padding = new System.Windows.Forms.Padding(10);
            
            this.lblDG_Muon.Text = "Chọn Độc Giả:";
            this.lblDG_Muon.Location = new System.Drawing.Point(20, 20);
            this.lblDG_Muon.AutoSize = true;
            
            this.cboDocGia_Muon.Location = new System.Drawing.Point(120, 15);
            this.cboDocGia_Muon.Width = 200;

            this.lblSach_Muon.Text = "Sách khả dụng:";
            this.lblSach_Muon.Location = new System.Drawing.Point(20, 60);
            this.lblSach_Muon.AutoSize = true;

            this.dgvSachKhaDung.Location = new System.Drawing.Point(20, 90);
            this.dgvSachKhaDung.Size = new System.Drawing.Size(400, 300);
            this.dgvSachKhaDung.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSachKhaDung.AllowUserToAddRows = false;
            this.dgvSachKhaDung.ReadOnly = true;

            this.btnChonSach.Text = ">> Chọn";
            this.btnChonSach.Location = new System.Drawing.Point(430, 200);
            this.btnChonSach.Size = new System.Drawing.Size(80, 40);

            this.lstSachChon.Location = new System.Drawing.Point(520, 90);
            this.lstSachChon.Size = new System.Drawing.Size(250, 250);

            this.btnXoaSachChon.Text = "Bỏ chọn";
            this.btnXoaSachChon.Location = new System.Drawing.Point(520, 350);
            this.btnXoaSachChon.Size = new System.Drawing.Size(100, 30);

            this.btnXacNhanMuon.Text = "XÁC NHẬN MƯỢN";
            this.btnXacNhanMuon.Location = new System.Drawing.Point(520, 400);
            this.btnXacNhanMuon.Size = new System.Drawing.Size(150, 50);
            this.btnXacNhanMuon.BackColor = System.Drawing.Color.LightGreen;
            
            this.tabMuon.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblDG_Muon, cboDocGia_Muon, lblSach_Muon, dgvSachKhaDung,
                btnChonSach, lstSachChon, btnXoaSachChon, btnXacNhanMuon
            });

            // Layout Tab Tra
            this.tabTra.Text = "Trả Sách";
            this.tabTra.Padding = new System.Windows.Forms.Padding(10);

            this.lblDG_Tra.Text = "Chọn Độc Giả:";
            this.lblDG_Tra.Location = new System.Drawing.Point(20, 20);
            this.lblDG_Tra.AutoSize = true;

            this.cboDocGia_Tra.Location = new System.Drawing.Point(120, 15);
            this.cboDocGia_Tra.Width = 200;

            this.dgvSachDangMuon.Location = new System.Drawing.Point(20, 60);
            this.dgvSachDangMuon.Size = new System.Drawing.Size(750, 300);
            this.dgvSachDangMuon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSachDangMuon.AllowUserToAddRows = false;
            this.dgvSachDangMuon.ReadOnly = true;

            this.btnTraSach.Text = "TRẢ SÁCH ĐÃ CHỌN";
            this.btnTraSach.Location = new System.Drawing.Point(600, 380);
            this.btnTraSach.Size = new System.Drawing.Size(170, 50);
            this.btnTraSach.BackColor = System.Drawing.Color.LightSalmon;

            this.tabTra.Controls.AddRange(new System.Windows.Forms.Control[] {
                lblDG_Tra, cboDocGia_Tra, dgvSachDangMuon, btnTraSach
            });

            // Main Form
            this.tabMain.Controls.Add(this.tabMuon);
            this.tabMain.Controls.Add(this.tabTra);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.tabMain);
            this.Name = "FrmMuonTra";
            this.Text = "Quản Lý Mượn Trả Sách";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.tabMain.ResumeLayout(false);
            this.tabMuon.ResumeLayout(false);
            this.tabMuon.PerformLayout();
            this.tabTra.ResumeLayout(false);
            this.tabTra.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
