namespace Vehiculos2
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
            this.label1 = new System.Windows.Forms.Label();
            this.BotonAcuatico = new System.Windows.Forms.RadioButton();
            this.botonTerrestre = new System.Windows.Forms.RadioButton();
            this.botonAereo = new System.Windows.Forms.RadioButton();
            this.botonAceptar = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(150, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "== Menu de opciones ==";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // BotonAcuatico
            // 
            this.BotonAcuatico.AutoSize = true;
            this.BotonAcuatico.Location = new System.Drawing.Point(15, 32);
            this.BotonAcuatico.Name = "BotonAcuatico";
            this.BotonAcuatico.Size = new System.Drawing.Size(153, 20);
            this.BotonAcuatico.TabIndex = 1;
            this.BotonAcuatico.TabStop = true;
            this.BotonAcuatico.Text = "Registrar un vehiculo";
            this.BotonAcuatico.UseVisualStyleBackColor = true;
            this.BotonAcuatico.CheckedChanged += new System.EventHandler(this.BotonAcuatico_CheckedChanged);
            // 
            // botonTerrestre
            // 
            this.botonTerrestre.AutoSize = true;
            this.botonTerrestre.Location = new System.Drawing.Point(15, 75);
            this.botonTerrestre.Name = "botonTerrestre";
            this.botonTerrestre.Size = new System.Drawing.Size(217, 20);
            this.botonTerrestre.TabIndex = 2;
            this.botonTerrestre.TabStop = true;
            this.botonTerrestre.Text = "Consultar Vehiculos registrados";
            this.botonTerrestre.UseVisualStyleBackColor = true;
            this.botonTerrestre.CheckedChanged += new System.EventHandler(this.botonTerrestre_CheckedChanged);
            // 
            // botonAereo
            // 
            this.botonAereo.AutoSize = true;
            this.botonAereo.Location = new System.Drawing.Point(15, 117);
            this.botonAereo.Name = "botonAereo";
            this.botonAereo.Size = new System.Drawing.Size(55, 20);
            this.botonAereo.TabIndex = 3;
            this.botonAereo.TabStop = true;
            this.botonAereo.Text = "Salir";
            this.botonAereo.UseVisualStyleBackColor = true;
            this.botonAereo.CheckedChanged += new System.EventHandler(this.botonAereo_CheckedChanged);
            // 
            // botonAceptar
            // 
            this.botonAceptar.Location = new System.Drawing.Point(187, 311);
            this.botonAceptar.Name = "botonAceptar";
            this.botonAceptar.Size = new System.Drawing.Size(94, 34);
            this.botonAceptar.TabIndex = 8;
            this.botonAceptar.Text = "ACEPTAR";
            this.botonAceptar.UseVisualStyleBackColor = true;
            this.botonAceptar.Click += new System.EventHandler(this.botonAceptar_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BotonAcuatico);
            this.groupBox1.Controls.Add(this.botonTerrestre);
            this.groupBox1.Controls.Add(this.botonAereo);
            this.groupBox1.Location = new System.Drawing.Point(91, 115);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(281, 152);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 512);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.botonAceptar);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton BotonAcuatico;
        private System.Windows.Forms.RadioButton botonTerrestre;
        private System.Windows.Forms.RadioButton botonAereo;
        private System.Windows.Forms.Button botonAceptar;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}

