using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.Migrations;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GroceSeeker
{
    public partial class ProductForm : Form
    {
        GrocerSeekerEntities database = new GrocerSeekerEntities();
        public ProductForm()
        {
            InitializeComponent();
            this.productDataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.productDataGridView_CellClick);
        }

        private void def()
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            bindingSource1.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
        }
        private void ProductForm_Load(object sender, EventArgs e)
        {
            def();
            bindingSource2.AddNew();
            productBindingSource.DataSource = database.products.ToList();

            var phone = Session.User.Phone;
            var data = database.users.Where(f => f.phone_number == phone).FirstOrDefault();

            if(data.cust_active == true)
            {
                groupBox2.Visible = false;
                button3.Visible = false;
                button4.Visible = false;
                button5.Visible = false;
            } else
            {
                groupBox3.Visible = false;
            }

            comboBox1.DataSource = database.categories.Where(f => f.is_active == true).ToList();
            comboBox1.DisplayMember = "name";
            comboBox1.ValueMember = "id";

            comboBox2.Items.Clear();
            var liststat = new List<string>()
            {
                "active",
                "inactive"
            };

            foreach(var  item in liststat )
            {
                comboBox2.Items.Add(item);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(bindingSource1.Current is product datapro)
            {
                datapro.category_id = (int)comboBox1.SelectedValue;

                if(radioButton1.Checked)
                {
                    datapro.unit_type = "countable";
                } else
                {
                    datapro.unit_type = "measurable";
                }

                var phone = Session.User.Phone;
                var dataidvendor = database.users.Where(f => f.phone_number == phone).FirstOrDefault();
                datapro.vendor_id = dataidvendor.id;
                datapro.price_per_unit = (int)numericUpDown1.Value;
                if(comboBox2.Text == "inactive")
                {
                    datapro.is_active = false;
                } else
                {
                    datapro.is_active = true;
                }
                datapro.unit_stock = (int)numericUpDown2.Value;
                if(string.IsNullOrEmpty(product_nameTextBox.Text) || numericUpDown1.Value == 0 || numericUpDown2.Value == 0 || radioButton1.Checked && radioButton2.Checked)
                {
                    label2.Text = "all input must be fill and stock more than 0";
                } else
                {
                    database.products.AddOrUpdate(datapro);
                    database.SaveChanges();
                    OnLoad(null);
                    def();
                    comboBox2.Text = "";
                    MessageBox.Show("Success save data", "Product", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            bindingSource1.AddNew();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
        }

        private void productDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(productBindingSource.Current is product datapro)
            {
                var data = database.products.AsNoTracking().FirstOrDefault(f => f.id == datapro.id);
                bindingSource1.Clear();
                bindingSource1.Add(data);
                comboBox1.Text = data.category.name;
                if(data.unit_type == "countable")
                {
                    radioButton1.Checked = true;
                } else
                {
                    radioButton2.Checked = true;
                }
                if(data.is_active == false)
                {
                    comboBox2.Text = "inactive";
                } else
                {
                    comboBox2.Text = "active";
                }

                numericUpDown1.Value = data.price_per_unit;
                numericUpDown2.Value = Convert.ToDecimal(data.unit_stock);
            }
        }

        private void productDataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (productDataGridView.Rows[e.RowIndex].DataBoundItem is product datapro)
            {
                if (e.ColumnIndex == dataGridViewTextBoxColumn10.Index) e.Value = datapro.category.name;
            } 
        }

        private void button4_Click(object sender, EventArgs e)
        {
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if(productBindingSource.Current is product datapro)
            {
                if(productDataGridView.SelectedRows.Count > 0)
                {
                    DialogResult res = MessageBox.Show("Do you want delete this data?", "Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (res == DialogResult.Yes)
                    {
                        var data = database.products.FirstOrDefault(f => f.id == datapro.id);
                        database.products.Remove(data);
                        database.SaveChanges();
                        OnLoad(null);
          
                        MessageBox.Show("Success delete data", "Product", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            def();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if(bindingSource2.Current is transaction datatrans)
            {
                var phone = Session.User.Phone;
                var data = database.users.Where(f => f.phone_number == phone).FirstOrDefault();
                var selectven = productDataGridView.SelectedRows[0].Cells[1].Value;
                int selectidven = Convert.ToInt32(selectven);
                var idven = database.users.Where(f => f.id == selectidven).FirstOrDefault();        
                if (data.cust_active == true)
                {
                    datatrans.customer_id = data.id;
                }

                datatrans.vendor_id = idven.id;

                var cells = productDataGridView.SelectedRows[0].Cells[0].Value;
                datatrans.product_id = Convert.ToInt32(cells);
                datatrans.quantity = (int)numericUpDown3.Value;
                datatrans.total_price = Convert.ToDecimal(label3.Text);

                var dataid = database.products.FirstOrDefault(f => f.id == datatrans.product_id);
                if (dataid.unit_stock >= (double)numericUpDown3.Value)
                {
                    if (dataid != null)
                    {
                        dataid.unit_stock -= (double)numericUpDown3.Value;
                        database.Entry(dataid).State = System.Data.Entity.EntityState.Modified;
                    }

                    datatrans.delivery_cost = Convert.ToDecimal(label4.Text);
                    datatrans.status = "pending";
                    database.transactions.Add(datatrans);
                    database.SaveChanges();
                    bindingSource2.Clear();
                    numericUpDown3.Value = 0;
                    label3.Text = 0.ToString();
                    label4.Text = 0.ToString();
                    OnLoad(null);
                    MessageBox.Show("Success save data", "Transaction", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    label2.Text = "Stock tidak mencukupi";
                }
            }
        }

        private double Haversine(double lat1, double lon1, double lat2, double lon2)
        {
            const double r = 6371;

            double dLat = ToRadians(lat2 - lat1);
            double dLon = ToRadians(lon2 - lon1);

            lat1 = ToRadians(lat1);
            lat2 = ToRadians(lat2);

            double a = Math.Sin(dLat/2) * Math.Sin(dLat/2) +
                       Math.Cos(lat1) * Math.Cos(lat2) *
                       Math.Sin(dLon/2) * Math.Sin(dLon/2); 

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return r * c;
        } 

        static double ToRadians(double angle)
        {
            return angle * (Math.PI / 180);
        }
        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {

            if (numericUpDown3.Value == 0)
            {
                label4.Text = "0";
                label3.Text = "0";
            }
            else
            {
                var hargapro = productDataGridView.SelectedRows[0].Cells["dataGridViewTextBoxColumn6"].Value;
                decimal hargatotal = Convert.ToDecimal(hargapro) * numericUpDown3.Value;
                label3.Text = hargatotal.ToString();

                var phone = Session.User.Phone;

                var data = database.users.Where(f => f.phone_number == phone).FirstOrDefault();
                var selectven = productDataGridView.SelectedRows[0].Cells["dataGridViewTextBoxColumn2"].Value;

                int selectidven = Convert.ToInt32(selectven);
                var idven = database.users.Where(f => f.id == selectidven).FirstOrDefault();

                double lat1 = idven.vendor_latitude ?? 0;
                double lat2 = data.cust_latitude ?? 0;
                double lon1 = idven.vendor_longitude ?? 0;
                double lon2 = idven.cust_longitude ?? 0;

                double distance = Haversine(lat1, lon1, lat2, lon2);
                double km = Math.Round(distance, 2) / 100;
                double delivery = 15000 * km;
                label4.Text = delivery.ToString("F2");
            }
        }
    }
}
