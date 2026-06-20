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
    public partial class CustomerReport : Form
    {
        public CustomerReport()
        {
            InitializeComponent();
        }

        private void CustomerReport_Load(object sender, EventArgs e)
        {
            CustomerCrystalReport pr = new CustomerCrystalReport();

            string path = @"D:\New folder (3)\Computer system\Computer system.rpt";

            pr.Load(path);

            crystalReportViewer1.ReportSource = pr;

            crystalReportViewer1.Refresh();
        }
    }
}
