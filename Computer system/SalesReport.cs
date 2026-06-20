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
    public partial class SalesReport : Form
    {
        public SalesReport()
        {
            InitializeComponent();
        }

        private void SalesReport_Load(object sender, EventArgs e)
        {
            SalesCrystalReport pr = new SalesCrystalReport();

            string path = @"D:\New folder (3)\Computer system\Computer system.rpt";

            pr.Load(path);

            crystalReportViewer2.ReportSource = pr;

            crystalReportViewer2.Refresh();
        }
    }
}
