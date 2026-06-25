using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
//using System.Data.OracleClient;


namespace SQL
{
    public partial class login : Form
    {
        public String Pharmacy = "1234";
        // public string ConnectionString = "HOST=localhost; User Id=kiswa;Password=123;Data Source=XE";
        //public string ConnectionString= @"Data Source=localhost:1521/xe; User Id=kiswa;Password=123";
        // public string ConnectionString = "Data Source=ORCL;User Id=kiswa;Password=123";
        public string ConnectionString = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" + "(CONNECT_DATA=(SERVICE_NAME=XE)));" + "User id=Pharmacy;Password=1234;";
        public login()
        {
            InitializeComponent();
        }

        private void login_Load(object sender, EventArgs e)
        {

        }

        

        

        private void loginbutton_Click(object sender, EventArgs e)
        {
            try
            {

                //txt_query.Clear();
                //txt_query.Text = "";
                OracleConnection con = new OracleConnection(ConnectionString);
                con.Open();
                String query = $"select * from users where User_Name='{name.Text}'";
                OracleCommand cmd = new OracleCommand(query, con);
                OracleDataReader reader = cmd.ExecuteReader();

                if (!(reader.HasRows))
                {
                    MessageBox.Show("user name not found ");
                }
                else
                {
                    while (reader.Read())
                    {
                        if (reader["password"].ToString() == password.Text)
                        {
                            this.Hide();
                            Homeform H=new Homeform();
                            H.Show();
                            
                        }
                        else
                        {
                            MessageBox.Show("Incorrect Password");
                        }
                        //    txt_query.Text += reader["ID"].ToString();
                        //  txt_query.Text += "   ";
                        //txt_query.Text += reader["Name"];
                        //   txt_query.Text += "   ";
                        // txt_query.Text += reader["Phone"];
                        // txt_query.Text += "   ";
                        //txt_query.Text += "\r\n";
                        //txt_query.Text = Environment.NewLine;
                    }
                }
                //   reader.Close();
                //String query1 = "commit name";
                //SqlCommand cmd1 = new SqlCommand(query1, con);
                //cmd1.ExecuteNonQuery();

                con.Close();
                // dataBind();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }

        }

        private void show_CheckedChanged(object sender, EventArgs e)
        {
            if (show.Checked) 
            { 
                password.UseSystemPasswordChar =false;
            }
            else 
            { 
                password.UseSystemPasswordChar = true;
            }
        }

        private void password_TextChanged(object sender, EventArgs e)
        {

            
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void name_TextChanged(object sender, EventArgs e)
        {

        }

        private void loginpage_Click(object sender, EventArgs e)
        {

        }
    }
}
