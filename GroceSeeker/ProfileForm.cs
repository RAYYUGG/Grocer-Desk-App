using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GroceSeeker
{
    public partial class ProfileForm : Form
    {
        GrocerSeekerEntities database = new GrocerSeekerEntities();
        public ProfileForm()
        {
            InitializeComponent();
        }

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            var phone = Session.User.Phone;
            var data = database.users.Where(f => f.phone_number == phone).ToList().FirstOrDefault();
            userBindingSource.DataSource = data;

            if(data.cust_active != false)
            {
                richTextBox1.Text = data.cust_address;
                vendor_nameTextBox.Enabled = false;
                vendor_latitudeTextBox.Enabled = false;
                vendor_longitudeTextBox.Enabled = false;
                richTextBox2.Enabled = false;
            } else if (data.vendor_active != false) 
            {
                richTextBox2.Text = data.vendor_address;
                cust_nameTextBox.Enabled = false;
                cust_latitudeTextBox.Enabled = false;
                cust_longitudeTextBox.Enabled = false;
                richTextBox1.Enabled = false;
            }
        }

        private void cust_activeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            vendor_activeCheckBox.Checked = false;
            cust_nameTextBox.Enabled = true;
            cust_latitudeTextBox.Enabled = true;
            cust_longitudeTextBox.Enabled = true;
            richTextBox1.Enabled = true;
        }

        private void vendor_activeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            cust_activeCheckBox.Checked = false;
            vendor_nameTextBox.Enabled = true;
            vendor_latitudeTextBox.Enabled = true;
            vendor_longitudeTextBox.Enabled = true;
            richTextBox2.Enabled = true;
        }

        private void AddData()
        {
            database.SaveChanges();
            OnLoad(null);
            userBindingSource.Clear();
            richTextBox1.Clear();
            richTextBox2.Clear();
            cust_activeCheckBox.Checked = false;
            vendor_activeCheckBox.Checked = false;
            MessageBox.Show("Succes add data");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (userBindingSource.Current is user datauser)
            {
                datauser.cust_address = richTextBox1.Text;
                datauser.vendor_address = richTextBox2.Text;

                if (cust_activeCheckBox.Checked)
                {
                    datauser.cust_active = true;
                }
                else if (vendor_activeCheckBox.Checked)
                {
                    datauser.vendor_active = true;
                }

                if (string.IsNullOrEmpty(phone_numberTextBox.Text) || string.IsNullOrEmpty(emailTextBox.Text) || cust_activeCheckBox.Checked && vendor_activeCheckBox.Checked)
                {
                    label4.Text = "Semua input harus terisi";
                }
                else
                {
                    if (phone_numberTextBox.TextLength <= 10 && 15 <= phone_numberTextBox.TextLength)
                    {
                        label4.Text = "Phone number minimal harus 10 digits dan maxmimal 15 digits";
                    }
                    if (cust_activeCheckBox.Checked == true)
                    {

                        if (string.IsNullOrEmpty(cust_nameTextBox.Text) || string.IsNullOrEmpty(richTextBox1.Text) || string.IsNullOrEmpty(cust_latitudeTextBox.Text) || string.IsNullOrEmpty(cust_longitudeTextBox.Text))
                        {
                            label4.Text = "Semua input customer harus terisi";
                        }
                        if (!emailTextBox.Text.Contains("@"))
                        {
                            label4.Text = "Pastikan email diisi dengan benar";
                        }
                        else
                        {
                            database.users.AddOrUpdate(datauser);
                            AddData();
                        }
                    }

                    if (vendor_activeCheckBox.Checked == true)
                    {
                        if (string.IsNullOrEmpty(vendor_nameTextBox.Text) || string.IsNullOrEmpty(vendor_latitudeTextBox.Text) || string.IsNullOrEmpty(vendor_longitudeTextBox.Text) || string.IsNullOrEmpty(richTextBox2.Text))
                        {
                            MessageBox.Show("Semua input vendor harus terisi");
                        }
                        if (!emailTextBox.Text.Contains("@"))
                        {
                            label4.Text = "Pastikan email diisi dengan benar";
                        }
                        else
                        {
                            database.users.AddOrUpdate(datauser);
                            AddData();
                        }
                    }
                }

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var phone = Session.User.Phone;
            var datarole = database.users.Where(f => f.phone_number == phone).FirstOrDefault();

            if(datarole.cust_active == true)
            {
                string role = "customer";
                MainForm main = new MainForm(role);
                main.ShowDialog();
                this.Hide();
            } else
            {
                string role = "vendor";
                MainForm main = new MainForm(role);
                main.ShowDialog();
                this.Hide();
            }
        }
    }
}
