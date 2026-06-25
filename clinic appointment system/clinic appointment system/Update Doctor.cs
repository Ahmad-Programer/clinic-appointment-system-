using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace clinic_appointment_system
{
    public partial class Update_Doctor : Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" +
            "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
            "(CONNECT_DATA=(SERVICE_NAME=XE)));" +
            "User Id=APPOINTMENT;Password=1234;";
        public Update_Doctor()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Doctor doctor = new Doctor();
            doctor.Show();
            this.Hide();
        }

        private void Update_Doctor_Load(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            try
            {
                con.Open();
                string query = "SELECT D_ID FROM DOCTORS";
                OracleCommand cmd = new OracleCommand(query, con);
                OracleDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string read = reader["D_ID"].ToString();
                    cmbD.Items.Add(read);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void cmbD_SelectedIndexChanged(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();
            String Query = "select * From DOCTORS where D_ID=:DOCTOR";
            OracleCommand cmd = new OracleCommand(Query, con);
            String selected_name = cmbD.SelectedItem.ToString();
            cmd.Parameters.Add("DOCTOR", selected_name);

            OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                String read = reader["D_NAME"].ToString();
                string read2 = reader["SPECIALIZATION"].ToString();
                string read3 = reader["EMAIL"].ToString();
                string read4 = reader["ADDRESS"].ToString();
                txtDN.Text = read;
                txtDS.Text = read2;
                txtDE.Text = read3;
                txtDA.Text = read4;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtDI1.Text != "" && txtDN1.Text != "" && txtDS1.Text != "" && txtDE1.Text != "" && txtDA1.Text !="")
            {
                OracleConnection con = new OracleConnection(ConnectionString);
                con.Open();
                string query = "Update DOCTORS SET D_ID='" + txtDI1.Text + "',D_NAME='" + txtDN1.Text + "',SPECIALIZATION='" + txtDS1.Text + "',EMAIL='" + txtDE1.Text + "',ADDRESS='"+txtDA1.Text+"', where D_ID='" + cmbD.Text + "'  ";
                OracleCommand cmd1 = new OracleCommand(query, con);
                cmd1.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Updated successfull ");
                txtDI1.Text = " ";
                txtDN1.Text = " ";
                txtDS1.Text = " ";
                txtDE1.Text = " ";
                txtDA1.Text = " ";
            }
            else
            {
                Console.WriteLine("Please fill all TextBoxes");
            }
        }
    }
}
