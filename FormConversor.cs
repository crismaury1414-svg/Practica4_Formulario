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
    public partial class FormConversor : Form
    {
        public FormConversor()
        {
            InitializeComponent();
        }

        private void FormConversor_Load(object sender, EventArgs e)
        
           
 

        {
            cmbOrigen.Items.Add("Peso Dominicano");
            cmbOrigen.Items.Add("Dólar");
            cmbOrigen.Items.Add("Euro");

            cmbDestino.Items.Add("Peso Dominicano");
            cmbDestino.Items.Add("Dólar");
            cmbDestino.Items.Add("Euro");

            cmbOrigen.SelectedIndex = 0;
            cmbDestino.SelectedIndex = 1;
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            double monto;
            if (!double.TryParse(txtMonto.Text, out monto))
            {
                MessageBox.Show("Por favor, introduce un número válido.");
                return;
            }

            double resultado = 0;
            string de = cmbOrigen.Text;
            string a = cmbDestino.Text;

            // Tasas de ejemplo
            double dolar = 1.0;
            double euro = 1.10;
            double peso = 0.017; // 1 peso ≈ 0.017 USD

            // Convertir a dólares primero
            if (de == "Peso Dominicano")
                monto = monto * peso;
            else if (de == "Euro")
                monto = monto / euro;
            // si es "Dólar" no hacer nada (ya está en USD)

            // Convertir de dólares a moneda destino
            if (a == "Peso Dominicano")
                resultado = monto / peso;
            else if (a == "Euro")
                resultado = monto * euro;
            else // "Dólar"
                resultado = monto;

            Resultado.Text = "Resultado: " + Math.Round(resultado, 2).ToString();
        }
    }
}
    
    


        
       