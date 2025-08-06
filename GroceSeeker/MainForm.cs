using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GroceSeeker
{
    public partial class MainForm : Form
    {
        GrocerSeekerEntities database = new GrocerSeekerEntities();
        public MainForm(string Role)
        {
            InitializeComponent();
            label4.Text = Role;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            var username = database.users.Where(f => f.phone_number == Session.User.Phone && f.cust_active == true).Select(f => f.cust_name).FirstOrDefault();
            var vendor = database.users.Where(f => f.phone_number == Session.User.Phone && f.vendor_active == true).Select(f => f.vendor_name).FirstOrDefault();
            if(username != null)
            {
                label3.Text = username.ToString();
            } else if(vendor != null)
            {
                label3.Text = vendor.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProfileForm profile = new ProfileForm();
            profile.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ProductForm product = new ProductForm();
            product.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            TransactionForm trans = new TransactionForm();
            trans.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 log = new Form1();
            log.Show();
            this.Hide();
        }
    }
}
