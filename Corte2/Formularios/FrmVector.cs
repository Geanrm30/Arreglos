using Corte2.Modelo;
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
    public partial class FrmVector : Form
    {
        Vector vector = new Vector();


        public FrmVector()
        {
            InitializeComponent();
        }
        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            vector.Agregar(int.Parse(tbNota.Text));
            lblMsn.Text = vector.Show();
        }
    }
}
