namespace Ejemplos_menu
{
    public partial class ejemplo : Form
    {
        Form2 ventana = new Form2();
        public ejemplo()
        {
            InitializeComponent();
            ventana = new Form2(this);
        }

        private void rsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ejemplo de menú", "Menú en C#", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
        }

        private void sumarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int a, b, suma;
            a = Convert.ToInt32(txtNum1.Text);
            b = Convert.ToInt32(txtNum2.Text);
            suma = a + b;
            lblResultado.Text = suma.ToString();
        }

        private void dividirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int a,b, dividir;                                   
            a = Convert.ToInt32(txtNum1);
            b = Convert.ToInt32(txtNum2.Text);
            dividir = a / b;
            lblResultado.Text = dividir.ToString();
        
            ventana.Visible = true;
            ejemplo.lblResultado.Text = txtDividir.Text;
            this.Close();
            
        }
    }
}
