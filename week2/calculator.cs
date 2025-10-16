using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace week2
{
    public partial class calculator : Form
    {
        string islem;
        int once, sonra;
        public calculator()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void button16_Click(object sender, EventArgs e)
        {
            once = Convert.ToInt32(textBox1.Text);
            textBox1.Text += "+";
            islem = "+";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            once = Convert.ToInt32(textBox1.Text);
            textBox1.Text += "-";
            islem = "-";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            once = Convert.ToInt32(textBox1.Text);
            textBox1.Text += "x";
            islem = "*";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            once = Convert.ToInt32(textBox1.Text);
            textBox1.Text += "/";
            islem = "/";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            string girilenText = textBox1.Text;
            int index = girilenText.IndexOfAny(new char[] { '+', '-', '*', '/' });
            sonra = Convert.ToInt32(girilenText.Substring(index + 1));
            if (islem == "+")
                textBox1.Text += " = " + Convert.ToString(once + sonra);
            else if (islem == "-")
                textBox1.Text += " = " + Convert.ToString(once - sonra);
            else if (islem == "*")
                textBox1.Text += " = " + Convert.ToString(once * sonra);
            else if (islem == "/")
                textBox1.Text += " = " + Convert.ToString(once / sonra);
        }

        private void calculator_Load(object sender, EventArgs e)
        {

        }
    }
}
