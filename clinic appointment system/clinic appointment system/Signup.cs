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
    public partial class Signup : Form
    {
        public string ConnectionString = "Data Source=(DESCRIPTION=" +
       "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
       "(CONNECT_DATA=(SERVICE_NAME=XE)));" +
       "User Id=APPOINTMENT;Password=1234;";
        byte[] imgbytes;
        public Signup()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                OracleConnection conn = new OracleConnection(ConnectionString);
                conn.Open();

                string query = "INSERT INTO USERS (NAME,PASSWORD, Email,PHONENO,Picture) " +
                          "VALUES ('" + txtN.Text + "', '" + txtP.Text + "', '" + txtE.Text + "', '" +
                          txtPh.Text + "', :img)";

                OracleCommand cmd = new OracleCommand(query, conn);
                OracleParameter p = cmd.CreateParameter();
                p.ParameterName = "img";
                p.OracleDbType = OracleDbType.Blob;
                p.Value =imgbytes;
                cmd.Parameters.Add(p);
                cmd.ExecuteNonQuery();
                conn.Close();
                txtN.Text = " ";
                txtP.Text = " ";
                txtE.Text = " ";
                txtPh.Text = " ";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Login s = new Login();
            s.Show();
            this.Hide();
        }

        private void Signup_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picB.Image = new Bitmap(ofd.FileName);
                FileStream fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read);
                imgbytes = new byte[fs.Length];
                fs.Read(imgbytes, 0, imgbytes.Length);
            }
        }
    }
}
