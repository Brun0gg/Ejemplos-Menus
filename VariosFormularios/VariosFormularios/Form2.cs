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
    public partial class Form2 : Form
    {
        private Form1 form1;
        public Form2(Form1 f1)
        {
            InitializeComponent();
            this.form1 = f1;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Cerrar(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Visible = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            form1.txtMostrar.Text=txtTexto.Text;
            this.Close();
        }
    }
}
