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
    public partial class Form2 : Form
    {

        public Form2()
        {
            InitializeComponent();
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            printlbl.Visible = true;
            int result =Convert.ToInt32( textBox1.Text )+ Convert.ToInt32(textBox2.Text);
            printlbl.Text = "Sum of " + textBox1.Text + " And " + textBox2.Text+" Is "+result;
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            printlbl.Visible = true;
            int result = Convert.ToInt32(textBox1.Text) - Convert.ToInt32(textBox2.Text);
            printlbl.Text = "Subtraction of " + textBox1.Text + " And " + textBox2.Text + " Is " + result;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            printlbl.Visible = true;
            int result = Convert.ToInt32(textBox1.Text) * Convert.ToInt32(textBox2.Text);
            printlbl.Text = "Multiplication of " + textBox1.Text + " And " + textBox2.Text + " Is " + result;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            printlbl.Visible = true;
            int result = Convert.ToInt32(textBox1.Text) / Convert.ToInt32(textBox2.Text);
            printlbl.Text = "Division of " + textBox1.Text + " And " + textBox2.Text + " Is " + result;
        }
    }
}
