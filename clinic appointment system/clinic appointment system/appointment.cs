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
    public partial class appointment : Form
    {
        public appointment()
        {
            InitializeComponent();
        }

        private void appointment_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            new_appointment n=new new_appointment();
            n.Show();
            this.Hide();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Delete_appointment delete_Appointment = new Delete_appointment();
            delete_Appointment.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Update_Appointment update_Appointment=new Update_Appointment();
            update_Appointment.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.Show();
            this.Hide();
        }
        private void button5_Click(object sender, EventArgs e)
        {

        }
    }
}
