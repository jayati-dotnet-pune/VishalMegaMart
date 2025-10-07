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
    public partial class DeleteProductForm : Form
    {
        static string conStrng = "Data Source=ENCDAPPUNLT0241;Initial Catalog=myEncora;Integrated Security=True";
        SqlConnection dbconnection = new SqlConnection(conStrng);

        public DeleteProductForm()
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

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a product to delete.");
                return;
            }
            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ProductID"].Value);

            string query = "DELETE FROM Products WHERE ProductID=@id";
            SqlCommand cmd = new SqlCommand(query, dbconnection);
            cmd.Parameters.AddWithValue("@id", id);

            dbconnection.Open();
            cmd.ExecuteNonQuery();
            dbconnection.Close();

            LoadProducts();
            MessageBox.Show("Product deleted.");
        }
    }
}
