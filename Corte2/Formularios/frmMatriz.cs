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
    public partial class frmMatriz: Form
    {
        int[,] matriz = new int[2, 2];
        int fila = 0, columna = 0 ;

        private String Mostrar()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Matriz:");
            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    sb.Append($"{matriz[i, j], 6}");
                }
                sb.AppendLine();

            }
            return sb.ToString();
        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            int valor = int.Parse(tbDatos.Text);
            matriz[fila, columna] = valor;
            tbDatos.Clear();
            lblMatriz.Text = Mostrar();

            columna++;
            if (columna == 2)
            {
                columna = 0;
                fila++;
            }
            if (fila == 2)
            {
                MessageBox.Show("Matriz llena");
                btnAgregar.Enabled = false;
            }
            tbDatos.Focus();
        }

        public frmMatriz()
        {
            InitializeComponent();
        }
    }
}
