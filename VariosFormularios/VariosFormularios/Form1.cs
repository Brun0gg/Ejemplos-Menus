using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VariosFormularios
{
    public partial class Form1 : Form
    {
        Form2 ventana;
        public Form1()
        {
            InitializeComponent();
            ventana = new Form2(this);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ventana.Visible = true;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
