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
    public partial class TransactionForm : Form
    {
        GrocerSeekerEntities database = new GrocerSeekerEntities();
        public TransactionForm()
        {
            InitializeComponent();
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView2.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView2_CellClick);
        }

        private void TransactionForm_Load(object sender, EventArgs e)
        {
            var datahistory = database.transactions.Where(f => f.status != "pending").Select(f => new { f.product.product_name, f.user1.cust_name, f.quantity, f.product.price_per_unit, f.total_price, f.delivery_cost, f.status }).ToList();
            dataGridView1.DataSource = datahistory;

            var datapending = database.transactions.Where(f => f.status == "pending").Select(f => new { f.product.product_name, f.user.vendor_name, f.quantity, f.product.price_per_unit, f.total_price, f.delivery_cost, f.status }).ToList();
            dataGridView2.DataSource = datapending;

            button1.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView1.SelectedRows.Count > 0)
            {
                label8.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
                label9.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
                label10.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
                label11.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
                label12.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
                label13.Text = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();
            }
        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if(dataGridView2.SelectedRows.Count > 0)
            {
                var phone = Session.User.Phone;
                var datauser = database.users.Where(f => f.phone_number == phone).FirstOrDefault();
                label8.Text = dataGridView2.SelectedRows[0].Cells[0].Value.ToString();
                label9.Text = dataGridView2.SelectedRows[0].Cells[1].Value.ToString();
                label10.Text = dataGridView2.SelectedRows[0].Cells[2].Value.ToString();
                label11.Text = dataGridView2.SelectedRows[0].Cells[3].Value.ToString();
                label12.Text = dataGridView2.SelectedRows[0].Cells[4].Value.ToString();
                label13.Text = dataGridView2.SelectedRows[0].Cells[5].Value.ToString();
                if (datauser.cust_active == true)
                {
                    button1.Visible = false;
                    button2.Visible = true;
                    button3.Visible = false;
                }
                else if (datauser.vendor_active == true)
                {
                    button1.Visible = true;
                    button2.Visible = false;
                    button3.Visible = true;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var data = database.transactions.FirstOrDefault(f => f.product.product_name == label8.Text);
            if(data != null)
            {
                data.status = "failed";
                data.product.unit_stock += Convert.ToDouble(label10.Text);
                database.Entry(data).State = System.Data.Entity.EntityState.Modified;
                database.SaveChanges();
            }
            OnLoad(null);
            MessageBox.Show("Success cancel data", "Transaction", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var data = database.transactions.FirstOrDefault(f => f.product.product_name == label8.Text);
            if(data != null)
            {
                data.status = "success";
                database.Entry(data).State = System.Data.Entity.EntityState.Modified;
                database.SaveChanges();
            }
            OnLoad(null);
            MessageBox.Show("Success save data", "Transaction", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var data = database.transactions.FirstOrDefault(f => f.product.product_name == label8.Text);
            if (data != null)
            {
                data.status = "failed";
                data.product.unit_stock += Convert.ToDouble(label10.Text);
                database.Entry(data).State = System.Data.Entity.EntityState.Modified;
                database.SaveChanges();
            }
            OnLoad(null);
            MessageBox.Show("Success cancel data", "Transaction", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
