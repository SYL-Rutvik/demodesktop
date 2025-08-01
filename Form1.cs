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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            printlbl.Visible = true;
            printlbl.Text="I AM "+ENTER_BTN.Text+" From "+textBox2.Text;
            //MessageBox.Show("I AM " + ENTER_BTN.Text + " from " + textBox2.Text);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void printlbl_Click(object sender, EventArgs e)
        {

        }
    }
}
