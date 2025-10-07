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
    public partial class StoreManagerForm : Form
    {
        static string conStrng = "Data Source=ENCDAPPUNLT0241;Initial Catalog=myEncora;Integrated Security=True";
        SqlConnection dbconnection = new SqlConnection(conStrng);
        private string username;

        public StoreManagerForm(string username)
        {
            InitializeComponent();
            this.username = username;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddProductForm addForm = new AddProductForm();
            addForm.ShowDialog();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            UpdateProductForm updateForm = new UpdateProductForm();
            updateForm.ShowDialog();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            DeleteProductForm deleteForm = new DeleteProductForm();
            deleteForm.ShowDialog();
        }

        private void btnview_Click(object sender, EventArgs e)
        {
            ViewProductsForm viewForm = new ViewProductsForm();
            viewForm.ShowDialog();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            this.Close();
            Login loginForm = new Login();
            loginForm.Show();
        }

        private void StoreManagerForm_Load(object sender, EventArgs e)
        {
            label2.Text = "Hi, " + username + "!";
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // You can leave this empty or add some logic
        }
        //private void label2_Click(object sender, EventArgs e)
        //{
        //    label2.Text = "Hi, " + username +"!";
        //}
    }
}
