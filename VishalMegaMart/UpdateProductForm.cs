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
    public partial class UpdateProductForm : Form
    {
        static string conStrng = "Data Source=ENCDAPPUNLT0241;Initial Catalog=myEncora;Integrated Security=True";
        SqlConnection dbconnection = new SqlConnection(conStrng);

        public UpdateProductForm()
        {
            InitializeComponent();
            LoadProducts();
        }
        private void LoadProducts()
        {
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Products", dbconnection);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a product to update.");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ProductID"].Value);
            string name = textBox1.Text.Trim();
            decimal price;

            if (string.IsNullOrEmpty(name) || !decimal.TryParse(textBox2.Text.Trim(), out price))
            {
                MessageBox.Show("Enter valid name and price.");
                return;
            }

            string query = "UPDATE Products SET ProductName=@name, Price=@price WHERE ProductID=@id";
            SqlCommand cmd = new SqlCommand(query, dbconnection);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@id", id);

            dbconnection.Open();
            cmd.ExecuteNonQuery();
            dbconnection.Close();

            LoadProducts();
            MessageBox.Show("Product updated.");
        }
    }
}
