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
    public partial class ProductReport : Form
    {
        public ProductReport()
        {
            InitializeComponent();
        }

        private void crystalReportViewer2_Load(object sender, EventArgs e)
        {
            ProductCrystalReport report = new ProductCrystalReport();

            string path = Application.StartupPath + @"D:\git hub\ComputerShop_Management_System\GUI\loginform\loginform.rpt";

            report.Load(path);

            crystalReportViewer2.ReportSource = report;

            crystalReportViewer2.Refresh();
        }
    }
}
