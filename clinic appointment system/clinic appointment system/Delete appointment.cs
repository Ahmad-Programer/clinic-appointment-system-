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
    public partial class Delete_appointment : Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" +
      "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
      "(CONNECT_DATA=(SERVICE_NAME=XE)));" +
      "User Id=APPOINTMENT;Password=1234;";
        public Delete_appointment()
        {
            InitializeComponent();
        }

        private void Delete_appointment_Load(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();
            String Query = "select APPOINTMENT_ID From APPOINTMENT";
            OracleCommand cmd = new OracleCommand(Query, con);
            OracleDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                String read = reader["PATIENT_ID"].ToString();
                cmb4.Items.Add(read);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string Message = "Check your coding";
                OracleConnection con = new OracleConnection(ConnectionString);
                con.Open();
                string query = "Delete from APPOINTMENT where APPOINTMENT_ID='" + cmb4.SelectedItem.ToString() + "' ";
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

        private void button1_Click(object sender, EventArgs e)
        {
            appointment a= new appointment();
            a.Show();
            this.Hide();
        }

        private void cmb4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
