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

namespace clinic_appointment_system
{
    public partial class daily_appointment : Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" +
           "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
           "(CONNECT_DATA=(SERVICE_NAME=XE)));" +
           "User Id=APPOINTMENT;Password=1234;";
        public daily_appointment()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            appointment a=new appointment();
            a.Show();
            this.Hide();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void daily_appointment_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.Clear(); 
            dt.Columns.Add("PATIENT_ID");
            dt.Columns.Add("APPOINTMENT_ID");
            dt.Columns.Add("APPOINTMENT_DATE");
            dt.Columns.Add("TIME");
            dt.Columns.Add("REASON");
            dt.Columns.Add("FEE");

            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();
            string Query = "Select * From APPOINMTMENT";
            OracleCommand cmd = new OracleCommand(Query, con);
            OracleDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                dt.Rows.Add(dr["PATIENT_ID"], dr["APPOINTMENT_ID"], dr["APPOINTMENT_DATE"], dr["TIME"], dr["REASON"], dr["FEE"]);
                dataGridView1.DataSource = dt;
            }

            con.Close();
        }
    }
}
