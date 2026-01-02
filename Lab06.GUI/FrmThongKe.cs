using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using Lab06.BUS;

namespace Lab06.GUI
{
    public partial class FrmThongKe : Form
    {
        public FrmThongKe()
        {
            InitializeComponent();
        }

        private void FrmThongKe_Load(object sender, EventArgs e)
        {
            // 1. Setup Report
            string reportPath = System.IO.Path.Combine(Application.StartupPath, "RptThongKeSach.rdlc");
            if (System.IO.File.Exists(reportPath))
            {
                ThongKeService service = new ThongKeService();
                var data = service.GetAll(); // List<dynamic> compatible with report datasource
                
                // Need to convert dynamic list to a concrete class or DataTable if ReportViewer has trouble with dynamic.
                // However, since we defined the report with specific fields, dynamic might work if properties match.
                // Safest to map to a class or use the existing list if properties match.
                // Let's try direct binding first, if fails we wrap.
                
                ReportDataSource rds = new ReportDataSource("DataSet1", data);
                reportViewer1.LocalReport.ReportPath = reportPath;
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.RefreshReport();
            }
            else
            {
                reportViewer1.Visible = false;
                lblNoReport.Visible = true;
            }

            // 2. Setup Chart
            cboChartType.SelectedIndex = 1; // Default to Pie as per image
            cboChartType.SelectedIndexChanged += cboChartType_SelectedIndexChanged;
            LoadChart();
        }

        private void LoadChart()
        {
            ThongKeService service = new ThongKeService();
            var list = service.GetBooksPerCategory();

            chart1.DataSource = list;
            chart1.Series[0].XValueMember = "TenLoai";
            chart1.Series[0].YValueMembers = "SoLuong";
            chart1.Series[0].IsValueShownAsLabel = true;
            chart1.Series[0].Name = "Sách theo thể loại";
            
            UpdateChartType();
        }

        private void cboChartType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateChartType();
        }

        private void UpdateChartType()
        {
            if (cboChartType.SelectedItem.ToString() == "Pie")
            {
                chart1.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            }
            else // Column
            {
                chart1.Series[0].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            }
        }
    }
}
