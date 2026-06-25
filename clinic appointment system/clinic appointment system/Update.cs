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
    public partial class Update : Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" +
       "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
       "(CONNECT_DATA=(SERVICE_NAME=XE)));" +
       "User Id=APPOINTMENT;Password=1234;";
        public Update()
        {
            InitializeComponent();
        }

        private void lbl_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            main m=new main();  
            m.Show();
            this.Hide();
        }

        private void Update_Load(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();
            String Query = "select Name From Users";
            OracleCommand cmd = new OracleCommand(Query,con);
            OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                String read = reader["Name"].ToString();
                cmb1.Items.Add(read);
            }
        }

        private void cmb1_SelectedIndexChanged(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();
            String Query = "select * From Users where name=:name";
            OracleCommand cmd = new OracleCommand(Query,con);
            String selected_name=cmb1.SelectedItem.ToString();
            cmd.Parameters.Add("name",selected_name);

            OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                String read = reader["Name"].ToString();
                string read2 = reader["Password"].ToString();
                string read3 = reader["Email"].ToString();
                string read4 = reader["PhoneNo"].ToString();
                txtN.Text = read;
                txtP.Text = read2;
                txtE.Text = read3;
                txtPh.Text = read4;

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (txtN1.Text != "" && txtP1.Text != "" && txtE1.Text != "" && txtPh1.Text != "")
            {
                OracleConnection con = new OracleConnection(ConnectionString);
                con.Open();
                string query = "Update USERS SET Name='" + txtN1.Text + "',PASSWORD='" + txtP1.Text + "',EMAIL='" + txtE1.Text + "',PHONENO='" + txtPh1.Text + "', where Name='" + txtN1.Text + "'  ";
                OracleCommand cmd1 = new OracleCommand(query, con);
                cmd1.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Updated successfull ");
                txtN1.Text = " ";
                txtP1.Text = " ";
                txtE1.Text = " ";
                txtPh1.Text = " ";
            }
            else 
            { 
                Console.WriteLine("Please fill all TextBoxes");
            }
        }
    }
}
