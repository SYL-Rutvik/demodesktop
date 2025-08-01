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
    public partial class tutorial5 : Form
    {
        public tutorial5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("hello world");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
