using System.Windows.Forms;

namespace Lab06.GUI
{
    partial class FrmLoaiSach
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtMaLoai, txtTenLoai;
        private DataGridView dgvLoai;
        private Button btnThem, btnSua, btnXoa;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtMaLoai = new TextBox { Left = 120, Top = 20, Width = 300, ReadOnly = true }; // Auto-increment usually, but let's see model
            this.txtTenLoai = new TextBox { Left = 120, Top = 50, Width = 300 };
            
            Label lblMa = new Label { Text = "Mã Loại:", Left = 20, Top = 20 };
            Label lblTen = new Label { Text = "Tên Loại:", Left = 20, Top = 50 };

            this.btnThem = new Button { Text = "Thêm", Left = 20, Top = 100 };
            this.btnSua = new Button { Text = "Sửa", Left = 100, Top = 100 };
            this.btnXoa = new Button { Text = "Xóa", Left = 180, Top = 100 };

            this.dgvLoai = new DataGridView { Left = 20, Top = 150, Width = 400, Height = 250 };

            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.dgvLoai.CellClick += new DataGridViewCellEventHandler(this.dgvLoai_CellClick);

            this.Controls.Add(lblMa);
            this.Controls.Add(txtMaLoai);
            this.Controls.Add(lblTen);
            this.Controls.Add(txtTenLoai);
            this.Controls.Add(btnThem);
            this.Controls.Add(btnSua);
            this.Controls.Add(btnXoa);
            this.Controls.Add(dgvLoai);

            this.Text = "Quản Lý Thể Loại";
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Size = new System.Drawing.Size(500, 500);
            this.dgvLoai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Load += new System.EventHandler(this.FrmLoaiSach_Load);
        }
    }
}
