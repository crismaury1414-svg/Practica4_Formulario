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
    public partial class FormRegistro : Form
    {
        public FormRegistro()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(
       txtNombre.Text, txtApellido.Text, txtEdad.Text, txtTelefono.Text,
       txtCorreo.Text, txtDireccion.Text, txtCedula.Text, txtSexo.Text,
       txtFechaNacimiento.Text, txtNacionalidad.Text, txtOcupacion.Text,
       txtEstadoCivil.Text
   );

            // Limpia los campos
            foreach (Control c in this.Controls)
            {
                if (c is TextBox) c.Text = "";
            }
        }
        private void FormRegistro_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("Nombre", "Nombre");
            dataGridView1.Columns.Add("Apellido", "Apellido");
            dataGridView1.Columns.Add("Edad", "Edad");
            dataGridView1.Columns.Add("Telefono", "Teléfono");
            dataGridView1.Columns.Add("Correo", "Correo");
            dataGridView1.Columns.Add("Direccion", "Dirección");
            dataGridView1.Columns.Add("Cedula", "Cédula");
            dataGridView1.Columns.Add("Sexo", "Sexo");
            dataGridView1.Columns.Add("FechaNacimiento", "Fecha Nacimiento");
            dataGridView1.Columns.Add("Nacionalidad", "Nacionalidad");
            dataGridView1.Columns.Add("Ocupacion", "Ocupación");
            dataGridView1.Columns.Add("EstadoCivil", "Estado Civil");
        }

    }
              



    

}
        
        

        
    

