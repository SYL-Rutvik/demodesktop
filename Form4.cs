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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            BackColor = Color.Pink;
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

            ForeColor = Color.White;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            ForeColor=Color.Blue;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            ForeColor = Color.Red;
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            BackColor = Color.Black;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            BackColor = Color.Green;
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {
            BackColor = Color.Blue;
        }
    }
}
