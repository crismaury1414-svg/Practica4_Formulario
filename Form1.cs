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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void formularioDeRegistroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormRegistro frm = new FormRegistro();
            frm.MdiParent = this;
            frm.Show();
        }

        private void conversorDeDivisasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormConversor frm = new FormConversor();
            frm.MdiParent = this;
            frm.Show();
        }

        private void serieFibonacciToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormFibonacci frm = new FormFibonacci();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}
