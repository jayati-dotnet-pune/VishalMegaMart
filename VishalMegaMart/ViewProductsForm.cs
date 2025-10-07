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
    public partial class ViewProductsForm : Form
    {
        static string conStrng = "Data Source=ENCDAPPUNLT0241;Initial Catalog=myEncora;Integrated Security=True";
        SqlConnection dbconnection = new SqlConnection(conStrng);

        public ViewProductsForm()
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
    }
}
