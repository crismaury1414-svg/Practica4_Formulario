namespace Practica4_Formulario
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.formularioDeRegistroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.conversorDeDivisasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.serieFibonacciToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 33);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.formularioDeRegistroToolStripMenuItem,
            this.conversorDeDivisasToolStripMenuItem,
            this.serieFibonacciToolStripMenuItem});
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(73, 29);
            this.menuToolStripMenuItem.Text = "Menu";
            // 
            // formularioDeRegistroToolStripMenuItem
            // 
            this.formularioDeRegistroToolStripMenuItem.Name = "formularioDeRegistroToolStripMenuItem";
            this.formularioDeRegistroToolStripMenuItem.Size = new System.Drawing.Size(295, 34);
            this.formularioDeRegistroToolStripMenuItem.Text = "Formulario de Registro";
            this.formularioDeRegistroToolStripMenuItem.Click += new System.EventHandler(this.formularioDeRegistroToolStripMenuItem_Click);
            // 
            // conversorDeDivisasToolStripMenuItem
            // 
            this.conversorDeDivisasToolStripMenuItem.Name = "conversorDeDivisasToolStripMenuItem";
            this.conversorDeDivisasToolStripMenuItem.Size = new System.Drawing.Size(295, 34);
            this.conversorDeDivisasToolStripMenuItem.Text = "Conversor de Divisas";
            this.conversorDeDivisasToolStripMenuItem.Click += new System.EventHandler(this.conversorDeDivisasToolStripMenuItem_Click);
            // 
            // serieFibonacciToolStripMenuItem
            // 
            this.serieFibonacciToolStripMenuItem.Name = "serieFibonacciToolStripMenuItem";
            this.serieFibonacciToolStripMenuItem.Size = new System.Drawing.Size(295, 34);
            this.serieFibonacciToolStripMenuItem.Text = "Serie Fibonacci";
            this.serieFibonacciToolStripMenuItem.Click += new System.EventHandler(this.serieFibonacciToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem formularioDeRegistroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem conversorDeDivisasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem serieFibonacciToolStripMenuItem;
    }
}

