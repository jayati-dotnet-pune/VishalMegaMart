using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace VishalMegaMart
{
    public partial class Login : Form
    {
        static string conStrng = "Data Source=ENCDAPPUNLT0241;Initial Catalog=myEncora;Integrated Security=True";
        static SqlConnection dbconnection = new SqlConnection(conStrng);

        public Login()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                dbconnection.Open();

                // Check credentials and fetch role
                string query = "SELECT Role FROM Users WHERE Username = @username AND Password = @password";
                SqlCommand cmd = new SqlCommand(query, dbconnection);
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string role = result.ToString();

                    if (role == "Manager")
                    {
                        // Open Store Manager Form
                        StoreManagerForm managerForm = new StoreManagerForm(username);
                        managerForm.Show();
                    }
                    else if (role == "Sales")
                    {
                        // Open Sales Person Form
                        SalesPersonForm salesForm = new SalesPersonForm(username);
                        salesForm.Show();
                    }
                    else
                    {
                        MessageBox.Show("Unknown role found in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    this.Hide(); // Hide the login form
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to database:\n" + ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
