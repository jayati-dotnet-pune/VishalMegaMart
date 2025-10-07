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
    public partial class AddProductForm : Form
    {
        static string conStrng = "Data Source=ENCDAPPUNLT0241;Initial Catalog=myEncora;Integrated Security=True";
        SqlConnection dbconnection = new SqlConnection(conStrng);
        public AddProductForm()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            string name = textBox2.Text.Trim();
            decimal price;

            if (string.IsNullOrEmpty(name) || !decimal.TryParse(textBox3.Text.Trim(), out price))
            {
                MessageBox.Show("Enter valid name and price.");
                return;
            }

            string query = "INSERT INTO Products (ProductName, Price) VALUES (@name, @price)";
            SqlCommand cmd = new SqlCommand(query, dbconnection);
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@price", price);

            dbconnection.Open();
            cmd.ExecuteNonQuery();
            dbconnection.Close();

            MessageBox.Show("Product added successfully.");
            this.Close();
        }
    
    }
}
