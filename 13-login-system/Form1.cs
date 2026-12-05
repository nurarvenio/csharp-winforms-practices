using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _13_login_system
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text;
            string password = textBox2.Text;

            if (username == "admin" &&  password == "1234")
            {
                MessageBox.Show("Welcome" + " " + username);
            }
            else if (username == "teacher" && password == "9876")
            {
                MessageBox.Show("Welcome" + " " + username);
            }
            else
            {
                MessageBox.Show("Invalid username or password!");
            }
                
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
