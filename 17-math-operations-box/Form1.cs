using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _16_math_operations_box
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Double sayi, result;

            sayi = Convert.ToDouble(textBox1.Text);

            if (radioButton2.Checked == true)
            {
                result = sayi * sayi * sayi;
                label3.Text = result.ToString();
            }
            else if (radioButton1.Checked == true)
            {
                result = sayi * sayi;
                label3.Text = result.ToString();
            }
            else if (radioButton3.Checked == true)
            {
                result = Math.Sqrt(sayi);
                label3.Text = result.ToString();
            }
            else
            {
                label3.Text = "Please Enter The One Math Operations";
            }

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
