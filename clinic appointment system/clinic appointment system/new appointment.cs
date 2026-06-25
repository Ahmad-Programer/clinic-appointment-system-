using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace clinic_appointment_system
{
    public partial class new_appointment : Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" +
      "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
      "(CONNECT_DATA=(SERVICE_NAME=XE)));" +
      "User Id=APPOINTMENT;Password=1234;";
        
        public new_appointment()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            appointment a =new appointment();
            //a.Show();
            this.Hide();
        }

        private void new_appointment_Load(object sender, EventArgs e)
        {
            OracleConnection con = new OracleConnection(ConnectionString);
            try
            {
                con.Open();
                string query = "SELECT Patient_id FROM PATIENTS";
                OracleCommand cmd = new OracleCommand(query, con);
                OracleDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string read = reader["Patient_id"].ToString();
                    cmb1.Items.Add(read);
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
         
            try
            {
                
                string query1 = "SELECT D_ID FROM DOCTORS";
                OracleCommand cmd = new OracleCommand(query1, con);
                OracleDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string read = reader["D_ID"].ToString();
                    cmb2.Items.Add(read);
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                OracleConnection con = new OracleConnection(ConnectionString);
                con.Open();
                string Query = "Insert into Appointment (Appointment_id,Appointment_Date,Time,Reason,Fee,Patient_id,D_id) Values('" + txtAid.Text + "','" + dt1.Text + "','" + txtT.Text + "','" + txtR.Text + "','" + txtF.Text + "','" + cmb1.SelectedIndex + "','" + cmb2.SelectedIndex + "') ";
                OracleCommand cmd = new OracleCommand(Query, con);
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Inserted Succesfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error", ex.Message);
            }
        }
    }
}
