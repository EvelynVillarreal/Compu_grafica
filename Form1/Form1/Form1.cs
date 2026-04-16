using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Form1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void exampleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Example frmExample = new Example();
            frmExample.MdiParent = this;
            frmExample.Show();
        }

        private void miRectangleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Rectangle frmRectangle = new Rectangle();
            frmRectangle.MdiParent = this;
            frmRectangle.Show();
        }
    }
}
