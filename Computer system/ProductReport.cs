using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Computer_system
{
    public partial class ProductReport : Form
    {
        public ProductReport()
        {
            InitializeComponent();
        }

        private void crystalReportViewer2_Load(object sender, EventArgs e)
        {

        }

        private void ProductReport_Load(object sender, EventArgs e)
        {
            ProductCrystalReport pr = new ProductCrystalReport();

            string path = @"D:\New folder (3)\Computer system\Computer system.rpt";

            pr.Load(path);

            crystalReportViewer2.ReportSource = pr;

            crystalReportViewer2.Refresh();
        }
    }
}
