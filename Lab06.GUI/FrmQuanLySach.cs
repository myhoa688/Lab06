using Lab06.BUS;
using Lab06.DAL;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Lab06.GUI
{
    public partial class FrmQuanLySach : Form
    {
        SachService sachService = new SachService();
        LoaiSachService loaiService = new LoaiSachService();

        public FrmQuanLySach()
        {
            InitializeComponent();
        }

        private void FrmQuanLySach_Load(object sender, EventArgs e)
        {
            cboLoai.DataSource = loaiService.GetAll();
            cboLoai.DisplayMember = "TenLoai";
            cboLoai.ValueMember = "MaLoai";

            dgvSach.DataSource = sachService.GetAll();
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMa.Text = dgvSach.Rows[e.RowIndex].Cells["MaSach"].Value.ToString();
                txtTen.Text = dgvSach.Rows[e.RowIndex].Cells["TenSach"].Value.ToString();
                txtNam.Text = dgvSach.Rows[e.RowIndex].Cells["NamXB"].Value.ToString();
                cboLoai.Text = dgvSach.Rows[e.RowIndex].Cells["TenLoai"].Value.ToString();

                string img = dgvSach.Rows[e.RowIndex].Cells["HinhAnh"].Value?.ToString();
                if (!string.IsNullOrEmpty(img) && File.Exists(img))
                    picSach.Image = Image.FromFile(img);
                else
                    picSach.Image = null;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            if (sachService.GetById(txtMa.Text) != null)
            {
                MessageBox.Show("Mã sách đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Saches s = new Saches
            {
                MaSach = txtMa.Text,
                TenSach = txtTen.Text,
                NamXB = int.Parse(txtNam.Text),
                MaLoai = (int)cboLoai.SelectedValue,
                HinhAnh = txtHinh.Text
            };
            sachService.Add(s);
            dgvSach.DataSource = sachService.GetAll();
            MessageBox.Show("Thêm mới thành công!", "Thông báo");
            ResetForm();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            Saches s = new Saches
            {
                MaSach = txtMa.Text,
                TenSach = txtTen.Text,
                NamXB = int.Parse(txtNam.Text),
                MaLoai = (int)cboLoai.SelectedValue,
                HinhAnh = txtHinh.Text
            };
            sachService.Update(s);
            dgvSach.DataSource = sachService.GetAll();
            MessageBox.Show("Cập nhật thành công!", "Thông báo");
            ResetForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (sachService.GetById(txtMa.Text) == null)
            {
                MessageBox.Show("Sách cần xóa không tồn tại!", "Thông báo");
                return;
            }

            DialogResult dr = MessageBox.Show("Bạn có muốn xóa không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                sachService.Delete(txtMa.Text);
                dgvSach.DataSource = sachService.GetAll();
                MessageBox.Show("Xóa thành công!", "Thông báo");
                ResetForm();
            }
        }

        private void txtTim_TextChanged(object sender, EventArgs e)
        {
            dgvSach.DataSource = sachService.Search(txtTim.Text);
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog o = new OpenFileDialog();
            if (o.ShowDialog() == DialogResult.OK)
            {
                txtHinh.Text = o.FileName;
                picSach.Image = Image.FromFile(o.FileName);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text) || string.IsNullOrWhiteSpace(txtTen.Text) || string.IsNullOrWhiteSpace(txtNam.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (txtMa.Text.Length != 6)
            {
                MessageBox.Show("Mã sách phải có 6 ký tự!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ResetForm()
        {
            txtMa.Clear();
            txtTen.Clear();
            txtNam.Clear();
            txtHinh.Clear();
            picSach.Image = null;
            if (cboLoai.Items.Count > 0) cboLoai.SelectedIndex = 0;
        }

        private void ExportExcel()
        {
            SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV|*.csv", FileName = "DanhSachSach.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    sw.WriteLine("MaSach,TenSach,NamXB,MaLoai,HinhAnh");
                    foreach (DataGridViewRow row in dgvSach.Rows)
                    {
                        if (row.IsNewRow) continue;
                        // Use dynamic properties or cell indices carefully. DataSource is List<dynamic>. 
                        // DataGridView might auto-generate columns. We can access cells by Name if bound, or Index.
                        // Based on SachService.GetAll(), property names are MaSach, TenSach, NamXB, TenLoai (not MaLoai), HinhAnh.
                        // We need MaLoai for re-import, but GetAll returns TenLoai. 
                        // Actually, for simple Export/Import, we might sacrifice exact MaLoai roundtrip if we only have TenLoai in grid.
                        // BUT, looking at `SachService.GetAll`, it selects `MaSach, TenSach, NamXB, TenLoai, HinhAnh`.
                        // It does NOT select MaLoai. This is a potential issue for Import if we only have TenLoai.
                        // We will export what we have.
                        
                        string ma = row.Cells["MaSach"].Value?.ToString();
                        string ten = row.Cells["TenSach"].Value?.ToString();
                        string nam = row.Cells["NamXB"].Value?.ToString();
                        string tenLoai = row.Cells["TenLoai"].Value?.ToString(); // Exporting TenLoai instead of Ma
                        string hinh = row.Cells["HinhAnh"].Value?.ToString();
                        
                        sw.WriteLine($"{ma},{ten},{nam},{tenLoai},{hinh}");
                    }
                }
                MessageBox.Show("Xuất file thành công!");
            }
        }

        private void ImportExcel()
        {
            OpenFileDialog ofd = new OpenFileDialog() { Filter = "CSV|*.csv" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string[] lines = File.ReadAllLines(ofd.FileName);
                    // Skip header
                    for (int i = 1; i < lines.Length; i++)
                    {
                        string[] parts = lines[i].Split(',');
                        if (parts.Length >= 4)
                        {
                            string ma = parts[0];
                            string ten = parts[1];
                            int nam = int.Parse(parts[2]);
                            string tenLoai = parts[3];
                            string hinh = parts.Length > 4 ? parts[4] : "";

                            // Resolve MaLoai from TenLoai
                            var listLoai = loaiService.GetAll(); // Assuming this returns List<LoaiSaches>
                            int maLoai = 1; // Default
                            foreach (var l in listLoai) 
                            {
                                if (l.TenLoai == tenLoai) 
                                {
                                    maLoai = l.MaLoai;
                                    break;
                                }
                            }

                            if (sachService.GetById(ma) == null)
                            {
                                Saches s = new Saches { MaSach = ma, TenSach = ten, NamXB = nam, MaLoai = maLoai, HinhAnh = hinh };
                                sachService.Add(s);
                            }
                        }
                    }
                    dgvSach.DataSource = sachService.GetAll();
                    MessageBox.Show("Import thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi Import: " + ex.Message);
                }
            }
        }
    }
}
