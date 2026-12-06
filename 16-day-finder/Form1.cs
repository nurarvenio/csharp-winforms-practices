using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _16_day_finder
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int day = Convert.ToInt32(textBox1.Text);

            switch (day)
            {
                case 1 : 
                    MessageBox.Show("Today Sunday");
                    break;
                case 2 :
                    MessageBox.Show("Today Monday");
                    break;
                case 3:
                    MessageBox.Show("Today Tuesday");
                    break;
                case 4:
                    MessageBox.Show("Today Wednesday ");
                    break;
                case 5:
                    MessageBox.Show("Today Thursday ");
                    break;
                case 6:
                    MessageBox.Show("Today Friday ");
                    break ;
                case 7:
                    MessageBox.Show("Today Saturday ");
                    break;
                default:
                    MessageBox.Show("Enter a number between 1 and 7.");
                    break;
            }
        }
    }
}
