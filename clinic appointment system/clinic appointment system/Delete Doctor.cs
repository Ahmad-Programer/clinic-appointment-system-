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
    public partial class Delete_Doctor : Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" +
      "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
      "(CONNECT_DATA=(SERVICE_NAME=XE)));" +
      "User Id=APPOINTMENT;Password=1234;";
        public Delete_Doctor()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Doctor doctor = new Doctor();
            doctor.Show();
            this.Hide();
        }

        private void Delete_Doctor_Load(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();
            String Query = "select D_ID From Doctors";
            OracleCommand cmd = new OracleCommand(Query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                String read = reader["D_ID"].ToString();
                cmb2.Items.Add(read);
            }
        }

        private void cmb2_SelectedIndexChanged(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();
            String Query = "select * From DOCTORS where D_ID=:D_id";
            OracleCommand cmd = new OracleCommand(Query, con);
            String selected_name = cmb2.SelectedItem.ToString();
            cmd.Parameters.Add("D_id", selected_name);

            OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                String read = reader["D_Name"].ToString();
                string read2 = reader["Specialization"].ToString();
                string read3 = reader["Email"].ToString();
                string read4 = reader["Address"].ToString();
                txtN2.Text = read;
                txtS2.Text = read2;
                txtE2.Text = read3;
                txtA2.Text = read4;

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string Message = "Check your coding";
                OracleConnection con = new OracleConnection(ConnectionString);
                con.Open();
                string query = "Delete from DOCTORS where D_ID='" + cmb2.SelectedItem.ToString()+ "' ";
                OracleCommand cmd1 = new OracleCommand(query, con);
                cmd1.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("deleted successful");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error", ex.Message);
            }
        }
    }
}
