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
    public partial class Update_Patient : Form
    {
        
        public string ConnectionString = "Data Source=(DESCRIPTION=" +
             "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
             "(CONNECT_DATA=(SERVICE_NAME=XE)));" +
             "User Id=APPOINTMENT;Password=1234;";

        public Update_Patient()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Patient p = new Patient();
            p.Show();
            this.Hide();
        }

        private void Update_Patient_Load(object sender, EventArgs e)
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
                    cmbp.Items.Add(read);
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

        private void cmbp_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtPAI.Text != "" && txtEP.Text != "" && txtPP.Text !="")
            {
                OracleConnection con = new OracleConnection(ConnectionString);
                con.Open();
                string query = "Update PATIENTS SET NAME='" + txtPAI.Text + "',EMAIL='" + txtEP.Text + "',PHONENO='" + txtPP.Text + "' where PATIENT_ID='" + cmbp.Text + "'  ";
                OracleCommand cmd1 = new OracleCommand(query, con);
                cmd1.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Updated successfull ");
                txtPAI.Text = " ";
                txtEP.Text = " ";
                txtPP.Text = " ";
            }
            else
            {
                Console.WriteLine("Please fill all TextBoxes");
            }
        }
    }
}
