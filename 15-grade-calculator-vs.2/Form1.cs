using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _15_grade_calculator_vs._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double grade = Convert.ToDouble(textBox1.Text);

            if (grade < 50)
            {
                MessageBox.Show("Your Letter Grade: FF (Failed)");
            }
            else if (grade < 70)
            {
                MessageBox.Show("Your Letter Grade: CC (Passed)");
            }
            else if (grade < 90)
            {
                MessageBox.Show("Your Letter Grade: BB (Good)");
            }
            else if (grade <= 100) 
            {
                MessageBox.Show("Your Letter Grade: AA (Excellent!)");
            }
            else
            {
                MessageBox.Show("Invalid grade! Please enter a number between 0 and 100.");
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
