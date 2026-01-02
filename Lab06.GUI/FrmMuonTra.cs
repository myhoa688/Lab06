using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Lab06.BUS;
using Lab06.DAL;

namespace Lab06.GUI
{
    public partial class FrmMuonTra : Form
    {
        private MuonTraService _service;
        private List<Saches> _selectedBooks;

        public FrmMuonTra()
        {
            InitializeComponent();
            _service = new MuonTraService();
            _selectedBooks = new List<Saches>();
            
            this.Load += FrmMuonTra_Load;
            
            // Tab Muon Events
            this.btnChonSach.Click += BtnChonSach_Click;
            this.btnXoaSachChon.Click += BtnXoaSachChon_Click;
            this.btnXacNhanMuon.Click += BtnXacNhanMuon_Click;

            // Tab Tra Events
            this.cboDocGia_Tra.SelectedIndexChanged += CboDocGia_Tra_SelectedIndexChanged;
            this.btnTraSach.Click += BtnTraSach_Click;
        }

        private void FrmMuonTra_Load(object sender, EventArgs e)
        {
            LoadReaders();
            LoadAvailableBooks();
            SetupGrids();
        }

        private void SetupGrids()
        {
            dgvSachKhaDung.AutoGenerateColumns = false;
            dgvSachKhaDung.Columns.Add("IDs", "Mã Sách");
            dgvSachKhaDung.Columns["IDs"].DataPropertyName = "MaSach";
            dgvSachKhaDung.Columns.Add("Names", "Tên Sách");
            dgvSachKhaDung.Columns["Names"].DataPropertyName = "TenSach";
            dgvSachKhaDung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvSachDangMuon.AutoGenerateColumns = false;
            dgvSachDangMuon.Columns.Add("IDPM", "Mã PM");
            dgvSachDangMuon.Columns["IDPM"].DataPropertyName = "MaPM";
            dgvSachDangMuon.Columns.Add("IDs", "Mã Sách");
            dgvSachDangMuon.Columns["IDs"].DataPropertyName = "MaSach";
            dgvSachDangMuon.Columns.Add("Names", "Tên Sách");
            dgvSachDangMuon.Columns["Names"].DataPropertyName = "TenSach";
            dgvSachDangMuon.Columns.Add("Date", "Ngày Mượn");
            dgvSachDangMuon.Columns["Date"].DataPropertyName = "NgayMuon";
            dgvSachDangMuon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void LoadReaders()
        {
            var readers = _service.GetAllDocGia();
            
            cboDocGia_Muon.DataSource = new List<DocGia>(readers); // Clone list to avoid shared binding issues if any
            cboDocGia_Muon.DisplayMember = "TenDG";
            cboDocGia_Muon.ValueMember = "MaDG";

            cboDocGia_Tra.DataSource = new List<DocGia>(readers);
            cboDocGia_Tra.DisplayMember = "TenDG";
            cboDocGia_Tra.ValueMember = "MaDG";
            cboDocGia_Tra.SelectedIndex = -1;
        }

        private void LoadAvailableBooks()
        {
            var books = _service.GetAvailableBooks();
            dgvSachKhaDung.DataSource = books;
        }

        // --- TAB MUON LOGIC ---

        private void BtnChonSach_Click(object sender, EventArgs e)
        {
            if (dgvSachKhaDung.SelectedRows.Count > 0)
            {
                var book = (Saches)dgvSachKhaDung.SelectedRows[0].DataBoundItem;
                if (!_selectedBooks.Any(b => b.MaSach == book.MaSach))
                {
                    _selectedBooks.Add(book);
                    RefreshSelectedBooksList();
                }
            }
        }

        private void BtnXoaSachChon_Click(object sender, EventArgs e)
        {
            if (lstSachChon.SelectedIndex != -1)
            {
                _selectedBooks.RemoveAt(lstSachChon.SelectedIndex);
                RefreshSelectedBooksList();
            }
        }

        private void RefreshSelectedBooksList()
        {
            lstSachChon.Items.Clear();
            foreach (var b in _selectedBooks)
            {
                lstSachChon.Items.Add($"{b.MaSach} - {b.TenSach}");
            }
        }

        private void BtnXacNhanMuon_Click(object sender, EventArgs e)
        {
            if (cboDocGia_Muon.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn độc giả!");
                return;
            }
            if (_selectedBooks.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 cuốn sách!");
                return;
            }

            string maDG = cboDocGia_Muon.SelectedValue.ToString();
            List<string> bookIds = _selectedBooks.Select(b => b.MaSach).ToList();

            if (_service.MuonSach(maDG, bookIds))
            {
                MessageBox.Show("Mượn sách thành công!");
                _selectedBooks.Clear();
                RefreshSelectedBooksList();
                LoadAvailableBooks(); 
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi mượn sách.");
            }
        }

        // --- TAB TRA LOGIC ---

        private void CboDocGia_Tra_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDocGia_Tra.SelectedValue != null && cboDocGia_Tra.SelectedIndex != -1)
            {
                // SelectedValue can be DocGia object if currently initializing
                // Safe cast
                string maDG = cboDocGia_Tra.SelectedValue as string;
                if (maDG == null && cboDocGia_Tra.SelectedValue is DocGia dg) maDG = dg.MaDG;
                
                // If standard binding, it's string
                if (maDG != null)
                {
                    var data = _service.GetBooksBorrowedBy(maDG);
                    dgvSachDangMuon.DataSource = data;
                }
            }
        }

        private void BtnTraSach_Click(object sender, EventArgs e)
        {
            if (dgvSachDangMuon.SelectedRows.Count > 0)
            {
                // Dynamic object binding
                dynamic item = dgvSachDangMuon.SelectedRows[0].DataBoundItem;
                int maPM = item.MaPM;
                string maSach = item.MaSach;

                if (_service.TraSach(maPM, maSach))
                {
                    MessageBox.Show("Trả sách thành công!");
                    // Refresh grid
                    CboDocGia_Tra_SelectedIndexChanged(null, null);
                    // Refresh available list in Tab 1
                    LoadAvailableBooks();
                }
                else
                {
                    MessageBox.Show("Lỗi khi trả sách.");
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sách cần trả.");
            }
        }
    }
}
