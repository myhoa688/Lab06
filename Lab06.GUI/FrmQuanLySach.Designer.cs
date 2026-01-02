using System.Windows.Forms;

namespace Lab06.GUI
{
    partial class FrmQuanLySach
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtMa, txtTen, txtNam, txtTim, txtHinh;
        private ComboBox cboLoai;
        private DataGridView dgvSach;
        private PictureBox picSach;
        private Button btnThem, btnSua, btnXoa, btnChonAnh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // Shift Inputs to Left=110
            txtMa = new TextBox { Left = 110, Top = 20, Width = 160 };
            txtTen = new TextBox { Left = 110, Top = 50, Width = 160 };
            txtNam = new TextBox { Left = 110, Top = 80, Width = 160 };
            cboLoai = new ComboBox { Left = 110, Top = 110, Width = 160 };
            txtHinh = new TextBox { Left = 110, Top = 140, Width = 160 };
            
            // Add Labels at Left=20
            Label lblMa = new Label { Text = "Mã Sách:", Left = 20, Top = 23, AutoSize = true };
            Label lblTen = new Label { Text = "Tên Sách:", Left = 20, Top = 53, AutoSize = true };
            Label lblNam = new Label { Text = "Năm XB:", Left = 20, Top = 83, AutoSize = true };
            Label lblLoai = new Label { Text = "Thể Loại:", Left = 20, Top = 113, AutoSize = true };
            Label lblHinh = new Label { Text = "Hình Ảnh:", Left = 20, Top = 143, AutoSize = true };
            Label lblTim = new Label { Text = "Tìm kiếm:", Left = 300, Top = 23, AutoSize = true };

            // Shift Search and Grid to Left=300
            txtTim = new TextBox { Left = 380, Top = 20, Width = 150 }; // Reduce width slightly or keep
            // Let's allow grid to take more space
            
            // Buttons
            btnThem = new Button { Text = "Thêm", Left = 30, Top = 180, Width = 80 };
            btnSua = new Button { Text = "Sửa", Left = 120, Top = 180, Width = 80 };
            btnChonAnh = new Button { Text = "Chọn ảnh", Left = 30, Top = 220, Width = 80 };
            btnXoa = new Button { Text = "Xóa", Left = 120, Top = 220, Width = 80 };
            
            // PictureBox
            picSach = new PictureBox { Left = 30, Top = 260, Width = 170, Height = 170, BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom };
            
            Button btnExport = new Button { Text = "Export", Left = 30, Top = 450 };
            Button btnImport = new Button { Text = "Import", Left = 120, Top = 450 };

            dgvSach = new DataGridView { Left = 300, Top = 50, Width = 650, Height = 450, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnChonAnh.Click += btnChonAnh_Click;
            btnExport.Click += (s, e) => ExportExcel();
            btnImport.Click += (s, e) => ImportExcel();
            txtTim.TextChanged += txtTim_TextChanged;
            dgvSach.CellClick += dgvSach_CellClick;

            this.Controls.AddRange(new Control[] {
                lblMa, lblTen, lblNam, lblLoai, lblHinh, lblTim,
                txtMa, txtTen, txtNam, cboLoai, txtHinh, txtTim,
                btnThem, btnSua, btnXoa, btnChonAnh, btnExport, btnImport,
                picSach, dgvSach
            });

            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Text = "Quản Lý Sách";
            this.Load += FrmQuanLySach_Load;
            this.Width = 1000;
            this.Height = 600;
        }
    }
}
