using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace VishalMegaMart
{
    public partial class CartForm : Form
    {
        private DataTable cartTable;

        public CartForm(DataTable cart)
        {
            InitializeComponent();
            cartTable = cart;
            this.Load += CartForm_Load;
        }
        private void CartForm_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = cartTable;
            UpdateTotal();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty.");
                return;
            }

            decimal total = 0;
            foreach (DataRow row in cartTable.Rows)
            {
                total += (decimal)row["Price"];
            }

            MessageBox.Show($"Purchase successful!\nTotal: ₹{total}", "Thank you", MessageBoxButtons.OK, MessageBoxIcon.Information);

            cartTable.Clear();  
            UpdateTotal();       
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an item to remove.");
                return;
            }

            foreach (DataGridViewRow row in dataGridView1.SelectedRows)
            {
                int rowIndex = row.Index;
                if (rowIndex >= 0 && rowIndex < cartTable.Rows.Count)
                {
                    cartTable.Rows.RemoveAt(rowIndex);
                }
            }
            UpdateTotal();
        }
        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in cartTable.Rows)
            {
                total += (decimal)row["Price"];
            }

            labelTotal.Text = "Total: ₹" + total.ToString("0.00");
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
