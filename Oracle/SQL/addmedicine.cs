using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace SQL
{
    public partial class addmedicine : Form
    {
        public String Pharmacy= "1234";
        // public string ConnectionString = "HOST=localhost; User Id=kiswa;Password=123;Data Source=XE";
        //public string ConnectionString= @"Data Source=localhost:1521/xe; User Id=kiswa;Password=123";
        // public string ConnectionString = "Data Source=ORCL;User Id=kiswa;Password=123";
        public string ConnectionString = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" + "(CONNECT_DATA=(SERVICE_NAME=XE)));" + "User id=Pharmacy;Password=1234;";
        public addmedicine()
        {
            InitializeComponent();
        }

        private void addmedicine_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
