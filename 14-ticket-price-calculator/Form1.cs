using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _13_ticket_price_calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string student =  textBox1.Text.ToLower();
            double age = Convert.ToDouble(textBox2.Text);

            if (student == "yes" || age < 18)
            {
                MessageBox.Show("Ticket price is 50$", "PRICE");
            }
            else if (age >= 65)
            {
                MessageBox.Show("Ticket price is 40$", "PRICE");
            }
            else
            {
                MessageBox.Show("Ticket price is 100$", "PRICE");
            }
        }
    }
}
