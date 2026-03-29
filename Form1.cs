using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_First_Dashboard
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            frmRegister reg = new frmRegister();
            reg.Show();
        }

        private void btnStoreStatus_Click(object sender, EventArgs e)
        {
            frmStoreStatus status = new frmStoreStatus();
            status.Show();
        }

        private void btnPricebook_Click(object sender, EventArgs e)
        {
            frmPricebook price = new frmPricebook();
            price.Show();
        }

        private void lblTime_Click(object sender, EventArgs e)
        {
            lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }

        private void btnVendors_Click(object sender, EventArgs e)
        {
            frmVendors ven = new frmVendors();
            ven.Show();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            frmUsers usr = new frmUsers();
            usr.Show();
        }
    }
}
