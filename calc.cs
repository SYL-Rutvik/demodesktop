using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demodesktop
{
    public partial class calc : Form
    {
        double firstNumber;
        double secondNumber;
        double ans;
        string op = "";
        public calc()
        {
            InitializeComponent();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "4";
            }
            else
            {
                richTextBox1.Text += "4";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "6";
            }
            else
            {
                richTextBox1.Text += "6";
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "2";
            }
            else
            {
                richTextBox1.Text += "2";
            }
        }

        private void calc_Load(object sender, EventArgs e)
        {

        }

        private void BTN_0_Click(object sender, EventArgs e)
        {
            if(richTextBox1.Text == "0"&&richTextBox1.Text!=null)
            {
                richTextBox1.Text = "0";
            }
            else
            {
                richTextBox1.Text += "0";
            }
        }

        private void BTN_1_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "1";
            }
            else
            {
                richTextBox1.Text += "1";
            }
        }

        private void BTN_3_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "3";
            }
            else
            {
                richTextBox1.Text += "3";
            }
        }

        private void BTN_5_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "5";
            }
            else
            {
                richTextBox1.Text += "5";
            }
        }

        private void BTN_7_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "7";
            }
            else
            {
                richTextBox1.Text += "0";
            }
        }

        private void BTN_8_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "8";
            }
            else
            {
                richTextBox1.Text += "8";
            }
        }

        private void BTN_9_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "0" && richTextBox1.Text != null)
            {
                richTextBox1.Text = "9";
            }
            else
            {
                richTextBox1.Text += "9";
            }
        }

        private void clear_Click(object sender, EventArgs e)
        {
            richTextBox1.Text = string.Empty;
        }

        private void sum_Click(object sender, EventArgs e)
        {
            firstNumber=Convert.ToDouble(richTextBox1.Text);
            richTextBox1.Text = string.Empty;
            op= "+";
        }

        private void sub_Click(object sender, EventArgs e)
        {
            firstNumber = Convert.ToDouble(richTextBox1.Text);
            richTextBox1.Text = string.Empty;
            op = "-";
        }

        private void mul_Click(object sender, EventArgs e)
        {
            firstNumber = Convert.ToDouble(richTextBox1.Text);
            richTextBox1.Text = string.Empty;
            op = "*";
        }

        private void div_Click(object sender, EventArgs e)
        {
            firstNumber = Convert.ToDouble(richTextBox1.Text);
            richTextBox1.Text = string.Empty;
            op = "/";
        }

        private void equal_Click(object sender, EventArgs e)
        {
            secondNumber = Convert.ToDouble(richTextBox1.Text);
            if (op == "+")
            {
                ans = firstNumber + secondNumber;
                richTextBox1.Text = ans.ToString();
            }
            else if (op == "-")
            {
                ans = firstNumber - secondNumber;
                richTextBox1.Text = ans.ToString();
            }
            else if (op == "*")
            {
                ans = firstNumber * secondNumber;
                richTextBox1.Text = ans.ToString();
            }
            else if (op == "/")
            {
                if (secondNumber != 0)
                {
                    ans = firstNumber / secondNumber;
                    richTextBox1.Text = ans.ToString();
                }
                else
                {
                    MessageBox.Show("Cannot divide by zero");
                    richTextBox1.Text = string.Empty;
                }
            }

        }
    }
}
