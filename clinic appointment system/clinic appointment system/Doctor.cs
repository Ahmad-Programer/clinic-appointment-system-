using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace clinic_appointment_system
{
    public partial class Doctor : Form
    {
        public Doctor()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            add_doctor a=new add_doctor();
            a.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Delete_Doctor a=new Delete_Doctor();
            a.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Update_Doctor a=new Update_Doctor();
            a.Show();
            this.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Dashboard d=new Dashboard();
            d.Show();
            this.Hide();

        }
    }
}
