using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;

namespace loginform
{
    public partial class SalesReport : Form
    {
        public SalesReport()
        {
            InitializeComponent();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
            SalesCrystalReport report = new SalesCrystalReport();

            string path = Application.StartupPath + @"D:\git hub\ComputerShop_Management_System\GUI\loginform\loginform.rpt";

            report.Load(path);

            crystalReportViewer1.ReportSource = report;

            crystalReportViewer1.Refresh();
        }
    }
}
