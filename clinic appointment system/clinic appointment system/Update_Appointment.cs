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
    public partial class Update_Appointment : Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" +
            "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
            "(CONNECT_DATA=(SERVICE_NAME=XE)));" +
            "User Id=APPOINTMENT;Password=1234;";
        public Update_Appointment()
        {
            InitializeComponent();
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            appointment a = new appointment();
            a.Show();
            this.Hide();
        }

        private void Update_Appointment_Load(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            try
            {
                con.Open();
                string query = "SELECT Appointment_ID FROM APPOINTMENT";
                OracleCommand cmd = new OracleCommand(query, con);
                OracleDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string read = reader["APPOINTMENT_ID"].ToString();
                    comboBox1.Items.Add(read);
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

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();
            String Query = "select * From DOCTORS where D_ID=:DOCTOR";
            OracleCommand cmd = new OracleCommand(Query, con);
            String selected_name = comboBox1.SelectedItem.ToString();
            cmd.Parameters.Add("DOCTOR", selected_name);

            OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                String read = reader["Patient_ID"].ToString();
                string read2 = reader["D_ID"].ToString();
                string read3 = reader["Appointment_Date"].ToString();
                string read4 = reader["Time"].ToString();
                String read5 = reader["Reason"].ToString();
                string read6 = reader["Fee"].ToString();

                txtP.Text = read;
                txtD.Text = read2;
                txtDa.Text = read3;
                txtT.Text = read4;
                txtR.Text = read5;
                txtF.Text = read6;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtP1.Text != "" && txtD1.Text != "" && dt1.Text != "" && txtT1.Text != "" && txtR1.Text != "" && txtF1.Text != "")
            {
                OracleConnection con = new OracleConnection(ConnectionString);
                con.Open();
                string query = "Update Appointment SET Patient_ID='" + txtP1.Text + "',Doctor_id='" + txtD1.Text + "',Appointment_Id='" + dt1.Text + ",'Time='" + txtT1.Text + "',Reason='" + txtR1.Text + "',Fee='" + txtF1.Text + "' where Appointment_id='" + comboBox1.Text + "'  ";
                OracleCommand cmd1 = new OracleCommand(query, con);
                cmd1.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Updated successfull ");
                txtP1.Text = " ";
                txtD1.Text = " ";
                dt1.Text = " ";
                txtT1.Text = " ";
                txtR1.Text = " ";
                txtF1.Text = " ";
            }
            else
            {
                Console.WriteLine("Please fill all TextBoxes");
            }
        }
    }
}
