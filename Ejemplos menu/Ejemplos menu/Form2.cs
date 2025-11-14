using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejemplos_menu
{
    public partial class Form2 : Form
    {
        private ejemplo ejemplo;
        public Form2(ejemplo f1)
        {
            InitializeComponent();
            this.ejemplo = f1;
        }

        private void txtDividir_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
