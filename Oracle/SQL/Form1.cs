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
//using System.Data.OracleClient;


namespace SQL
{
    public partial class Form1 : Form
    {
        public  String test="123";
       // public string ConnectionString = "HOST=localhost; User Id=kiswa;Password=123;Data Source=XE";
		//public string ConnectionString= @"Data Source=localhost:1521/xe; User Id=kiswa;Password=123";
       // public string ConnectionString = "Data Source=ORCL;User Id=kiswa;Password=123";
        public string ConnectionString = "Data Source=(DESCRIPTION=" + "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" + "(CONNECT_DATA=(SERVICE_NAME=XE)));" + "User id=test;Password=123;";

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                txt_query.Clear();
                txt_query.Text = "";
                OracleConnection con = new OracleConnection(ConnectionString);
                con.Open();
                String query = "select * from users";
                OracleCommand cmd = new OracleCommand(query, con);
                OracleDataReader reader = cmd.ExecuteReader();
               
                if (!(reader.HasRows))
                {
                    txt_query.Text = "No Data Found";
                }
                else
                {
                    while (reader.Read())
                    {
                        txt_query.Text += reader["ID"].ToString();
                        txt_query.Text += "   ";
                        txt_query.Text += reader["Name"];
                     //   txt_query.Text += "   ";
                       // txt_query.Text += reader["Phone"];
                        txt_query.Text += "   ";
                       txt_query.Text += "\r\n";
                        //txt_query.Text = Environment.NewLine;
                    }
                }
             //   reader.Close();
                //String query1 = "commit name";
                //SqlCommand cmd1 = new SqlCommand(query1, con);
              //cmd1.ExecuteNonQuery();

                con.Close();
               // dataBind();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {

                txt_query.Text = "";

                OracleConnection con = new OracleConnection(ConnectionString);
                con.Open();
                String query = "insert into users values(" + txt_id.Text + " , '" + txt_name.Text + "')";
                OracleCommand cmd = new OracleCommand(query, con);
              //  OracleDataReader reader = cmd.ExecuteOracleNonQuery();
                cmd.ExecuteNonQuery();
                txt_query.Text = "Data Inserted Successfully";

                con.Close();
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

 
        private void Form1_Load(object sender, EventArgs e)
        {
           // txt_name.Text = Form2.testing;  to get value from Form 2
           
        }

        private void btn_Create_Click(object sender, EventArgs e)
        {
            int cnt=0;
            OracleConnection con = new OracleConnection(ConnectionString);
            con.Open();
            OracleConnection con1 = new OracleConnection(ConnectionString);
            con1.Open();
            String query2 = "CREATE TABLE Persons (P_Id int NOT NULL UNIQUE , LastName varchar(255) NOT NULL)";
             // String query1 = "select table_name from all_tables where table_name = 'Persons' and owner='kiswa') CREATE TABLE Persons (P_Id int NOT NULL UNIQUE , LastName varchar(255) NOT NULL)";
           // String query1 = "If not exists (select table_name from all_tables where table_name = 'Persons' and owner='kiswa') Select 1 Else Select 0";
            String query1 = "SELECT count(*) from user_tables where table_name = 'PERSONS'";
          //  String query1 = "if exists (select 1 from sysobjects where name = 'Persons')f";
         
            OracleCommand cmd = new OracleCommand(query1, con);
          //  OracleDataReader reader = cmd.ExecuteReader();
            OracleCommand cmd2 = new OracleCommand(query2, con1);
            int flag = Convert.ToInt32(cmd.ExecuteScalar());
          //  if(Convert.ToInt32(reader["cnt"])==0)
            if (flag==0)
            {
                cmd2.ExecuteNonQuery();
                MessageBox.Show("Table Created Successfully"); 
            }
            else
            {
                MessageBox.Show("Table Already Exists");
            }
        }

      

    }
}




