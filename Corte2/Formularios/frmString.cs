using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Corte2.Formularios
{
    public partial class frmString: Form
    {
        public frmString()
        {
            InitializeComponent();
        }

        private string contar(int tamaño, string frase)
        {
            return "Faltan: " + (tamaño - frase.Length );

        }

        private void tbtexto_TextChanged(object sender, EventArgs e)
        {
            Evaluar(ref tbtexto);
            lblLetras.Text = contar(tbtexto.MaxLength, tbtexto.Text);

        }
        private void Evaluar(ref TextBox tb)
        {
            string texto = tb.Text;
            if (texto.Length <= 50)
            {
                tbtexto.ForeColor = Color.Green;
            }
            else if (texto.Length >= 31 && texto.Length <= 50)
            {
                tbtexto.ForeColor = Color.Yellow;
            }
            else
            {
                tbtexto.ForeColor = Color.Red;
            }
        }
    }
}
