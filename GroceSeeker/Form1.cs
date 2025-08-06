using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GroceSeeker
{
    public partial class Form1 : Form
    {
        GrocerSeekerEntities database = new GrocerSeekerEntities();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var list = new List<string>()
            {
                "customer",
                "vendor"
            };

            foreach (var item in list)
            {
                comboBox1.Items.Add(item);
            }

            label4.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string phone = phone_numberTextBox.Text;
            string Password = passwordTextBox.Text;
            string Role = comboBox1.Text;

            Session.User.Phone = phone;

            if(comboBox1.Text == "customer")
            {
                bool custact = true;
                var data = database.users.FirstOrDefault(f => f.phone_number == phone && f.password == Password && f.cust_active == custact && f.vendor_active == false);

                if (data != null)
                {
                    MainForm main = new MainForm(Role);
                    main.Show();
                    this.Hide();
                } else
                {
                    MessageBox.Show("Akun tidak dapat ditemukan", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            } else if (comboBox1.Text == "vendor")
            {
                bool venact = true;
                var data = database.users.FirstOrDefault(f => f.phone_number == phone && f.password == Password && f.cust_active == false && f.vendor_active == venact);

                if (data != null)
                {
                    MainForm main = new MainForm(Role);
                    main.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Akun tidak dapat ditemukan", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }


        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            CreateNewAcc createNewAcc = new CreateNewAcc();
            createNewAcc.Show();
            this.Hide();
        }
    }
}
