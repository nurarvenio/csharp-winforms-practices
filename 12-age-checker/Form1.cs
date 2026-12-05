using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _12_age_checker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double age = Convert.ToDouble(textBox1.Text);

            if (age <= 10)
            {
                MessageBox.Show("You are kids.", "Age Checker");
            }
            else if (age < 18)
            {
                MessageBox.Show("You are young.", "Age Checker");
            }
            else
            {
                MessageBox.Show("You are adults.", "Age Checker");
            }
        }
    }
}
