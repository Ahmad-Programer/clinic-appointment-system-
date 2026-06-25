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
    public partial class Delete_Patient : Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" +
       "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
       "(CONNECT_DATA=(SERVICE_NAME=XE)));" +
       "User Id=APPOINTMENT;Password=1234;";
        public Delete_Patient()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Patient patient = new Patient();
            patient.Show();
            this.Hide();
        }

        private void Delete_Patient_Load(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();
            String Query = "select PATIENT_ID From PATIENTS";
            OracleCommand cmd = new OracleCommand(Query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                String read = reader["PATIENT_ID"].ToString();
                cmb3.Items.Add(read);
            }
        }

        private void cmb3_SelectedIndexChanged(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();
            String Query = "select * From PATIENTS where PATIENT_ID=:Patient_id";
            OracleCommand cmd = new OracleCommand(Query, con);
            String selected_name = cmb3.SelectedItem.ToString();
            cmd.Parameters.Add("Patient_id", selected_name);

            OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                String read = reader["NAME"].ToString();
             
                txtPN.Text = read;
                
               

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string Message = "Check your coding";
                OracleConnection con = new OracleConnection(ConnectionString);
                con.Open();
                string query = "Delete from PATIENTS where PATIENT_ID='" + cmb3.SelectedItem.ToString() + "' ";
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
