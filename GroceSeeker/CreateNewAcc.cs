using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GroceSeeker
{
    public partial class CreateNewAcc : Form
    {
        GrocerSeekerEntities database = new GrocerSeekerEntities();
        public CreateNewAcc()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CreateNewAcc_Load(object sender, EventArgs e)
        {
            label6.Visible = false;
            bindingSource1.AddNew();
            vendor_activeCheckBox.Checked = false;
            cust_activeCheckBox.Checked = false;
        }

        private void AddData()
        {
            database.SaveChanges();
            OnLoad(null);
            bindingSource1.Clear();
            richTextBox1.Clear();
            richTextBox2.Clear();
            textBox1.Clear();
            cust_activeCheckBox.Checked = false;
            vendor_activeCheckBox.Checked = false;
            MessageBox.Show("Succes add data");
        }

        private bool validpassword(string password)
        {
            string pattern = @"^(?=.[a-z])(?=.[A-Z])(?=.*/d).{8,}$";
            return Regex.IsMatch(password, pattern);
        }

        private string MD5Hash(string input)
        {
            using(MD5 md5 = MD5.Create())
            {
                byte[] inputHash = Encoding.UTF8.GetBytes(input);
                byte[] hashByte = md5.ComputeHash(inputHash);

                StringBuilder sb = new StringBuilder();
                foreach(var b in hashByte)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(bindingSource1.Current is user datauser)
            {
                datauser.cust_address = richTextBox1.Text;
                datauser.vendor_address = richTextBox2.Text;
                datauser.password = MD5Hash(passwordTextBox.Text);

                if (cust_activeCheckBox.Checked)
                {
                    datauser.cust_active = true;
                }
                else if (vendor_activeCheckBox.Checked)
                {
                    datauser.vendor_active = true;
                }

                if (string.IsNullOrEmpty(phone_numberTextBox.Text) || string.IsNullOrEmpty(emailTextBox.Text) || string.IsNullOrEmpty(passwordTextBox.Text) || string.IsNullOrEmpty(textBox1.Text) || cust_activeCheckBox.Checked && vendor_activeCheckBox.Checked) 
                {
                    MessageBox.Show("Semua input harus terisi");
                } else
                {
                    if (passwordTextBox.Text != textBox1.Text)
                    {
                        label6.Visible = true;
                    }
                    if (validpassword(passwordTextBox.Text))
                    {
                        MessageBox.Show("Password harus mengandung huruf besar, huruf kecil, angka, dan minimal 8 karakter");
                    }
                    if (phone_numberTextBox.TextLength <= 10 && 15 <= phone_numberTextBox.TextLength)
                    {
                        MessageBox.Show("Phone number minimal harus 10 digits dan maxmimal 15 digits");
                    }
                    if (cust_activeCheckBox.Checked == true)
                    {
                       
                        if (string.IsNullOrEmpty(cust_nameTextBox.Text) || string.IsNullOrEmpty(richTextBox1.Text) || string.IsNullOrEmpty(cust_latitudeTextBox.Text) || string.IsNullOrEmpty(cust_longitudeTextBox.Text))
                        { 
                            MessageBox.Show("Semua input customer harus terisi");
                        }
                        else
                        {
                            database.users.Add(datauser);
                            AddData();
                        }
                    }

                    if (vendor_activeCheckBox.Checked == true)
                    {
                        if(string.IsNullOrEmpty(vendor_nameTextBox.Text) || string.IsNullOrEmpty(vendor_latitudeTextBox.Text) || string.IsNullOrEmpty(vendor_longitudeTextBox.Text) || string.IsNullOrEmpty(richTextBox2.Text))
                        {
                            MessageBox.Show("Semua input vendor harus terisi");
                        }
                        if (!emailTextBox.Text.Contains("@"))
                        {
                            MessageBox.Show("Pastikan email diisi dengan benar");
                        }
                        else {
                            database.users.Add(datauser);
                            AddData();
                        }
                    }
                }

            }
        }

        private void vendor_activeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            groupBox2.Enabled = vendor_activeCheckBox.Checked;
        }

        private void cust_activeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            groupBox1.Enabled = cust_activeCheckBox.Checked;
        }
    }
}
