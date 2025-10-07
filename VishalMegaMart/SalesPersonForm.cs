using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VishalMegaMart
{
    public partial class SalesPersonForm : Form
    {
        static string conStrng = "Data Source=ENCDAPPUNLT0241;Initial Catalog=myEncora;Integrated Security=True";
        SqlConnection dbconnection = new SqlConnection(conStrng);

        private string username;
        private DataTable cartTable;

        public SalesPersonForm(string username)
        {
            InitializeComponent();
            this.username = username;
        }
        private void SalesPersonForm_Load(object sender, EventArgs e)
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            LoadProducts();
            InitializeCart();
        }
        private void LoadProducts()
        {
            string query = "SELECT ProductID, ProductName, Price FROM Products";
            SqlDataAdapter adapter = new SqlDataAdapter(query, dbconnection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        private void InitializeCart()
        {
            cartTable = new DataTable();
            cartTable.Columns.Add("ProductID", typeof(int));
            cartTable.Columns.Add("ProductName", typeof(string));
            cartTable.Columns.Add("Price", typeof(decimal));
        }
        //private void btnAddToCart_Click(object sender, EventArgs e)
        //{
        //    if (dataGridView1.SelectedRows.Count == 0)
        //    {
        //        MessageBox.Show("Please select a product to add to cart.");
        //        return;
        //    }

        //    DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
        //    int id = Convert.ToInt32(selectedRow.Cells["ProductID"].Value);
        //    string name = selectedRow.Cells["ProductName"].Value.ToString();
        //    decimal price = Convert.ToDecimal(selectedRow.Cells["Price"].Value);

        //    cartTable.Rows.Add(id, name, price);
        //}
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to add to cart.");
                return;
            }

            try
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                int id = Convert.ToInt32(selectedRow.Cells["ProductID"].Value);
                string name = selectedRow.Cells["ProductName"].Value.ToString();
                decimal price = Convert.ToDecimal(selectedRow.Cells["Price"].Value);

                cartTable.Rows.Add(id, name, price);

                MessageBox.Show($"'{name}' added to cart.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding to cart: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CartForm cartForm = new CartForm(cartTable); // pass cart table
            cartForm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            new Login().Show();
        }
    }
}
