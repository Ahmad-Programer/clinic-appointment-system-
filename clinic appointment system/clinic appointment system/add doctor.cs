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
    public partial class add_doctor : Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" +
       "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
       "(CONNECT_DATA=(SERVICE_NAME=XE)));" +
       "User Id=APPOINTMENT;Password=1234;";
        public add_doctor()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Doctor doctor = new Doctor();
            doctor.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                OracleConnection con = new OracleConnection(ConnectionString);
                con.Open();
                string Query = "Insert into DOCTORS (D_ID,D_NAME,SPECIALIZATION,EMAIL,ADDRESS) Values('" + txtD.Text + "','" + txtDN.Text + "','" + txtS.Text + "','" + txtDE.Text + "','" + txtDA.Text +"') ";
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
