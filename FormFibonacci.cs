using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica4_Formulario
{
    public partial class FormFibonacci : Form
    {
        public FormFibonacci()
        {
            InitializeComponent();
        }

        private void txtResultado_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            int limite;

            // Validar entrada
            if (!int.TryParse(txtNumero.Text, out limite) || limite <= 0)
            {
                MessageBox.Show("Por favor, ingresa un número válido mayor que 0.");
                return;
            }

            // Generar la serie de Fibonacci
            List<int> serie = new List<int>();
            int a = 0, b = 1, c = 0;

            serie.Add(a);

            while (b <= limite)
            {
                serie.Add(b);
                c = a + b;
                a = b;
                b = c;
            }

            // Mostrar resultado en el TextBox
            txtResultado.Text = string.Join(", ", serie);
        }
    }
}
