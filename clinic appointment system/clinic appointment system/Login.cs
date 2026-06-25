using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
namespace clinic_appointment_system
{
    public partial class Login : Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" +
        "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
        "(CONNECT_DATA=(SERVICE_NAME=XE)));" +
        "User Id=APPOINTMENT;Password=1234;";
        public Login()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Signup signup = new Signup();
            signup.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();
            string query = "select Name,password from users";
            OracleCommand cmd1 = new OracleCommand(query, con);
            OracleDataReader reader = cmd1.ExecuteReader();

            if (reader.HasRows)
            {

                while (reader.Read())
                {
                    if (reader["Name"].ToString() == txtName.Text && reader["password"].ToString() == txtPassword.Text)
                    {
                        MessageBox.Show("Login Successful");

                        Dashboard dashboard = new Dashboard();
                        dashboard.Show();
                        this.Hide();
                        return;
                    }
                    else { Console.WriteLine("User Not found"); }
                }
            }
                

            }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Application.Exit();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
