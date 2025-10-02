namespace Vehiculos2
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.etiquetaMarca = new System.Windows.Forms.Label();
            this.etiquetaModelo = new System.Windows.Forms.Label();
            this.etiquetaCapacidad = new System.Windows.Forms.Label();
            this.etiquetaAtributo1 = new System.Windows.Forms.Label();
            this.etiquetaAtributo2 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.valorObjeto = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // etiquetaMarca
            // 
            this.etiquetaMarca.AutoSize = true;
            this.etiquetaMarca.Location = new System.Drawing.Point(89, 127);
            this.etiquetaMarca.Name = "etiquetaMarca";
            this.etiquetaMarca.Size = new System.Drawing.Size(45, 16);
            this.etiquetaMarca.TabIndex = 0;
            this.etiquetaMarca.Text = "Marca";
            // 
            // etiquetaModelo
            // 
            this.etiquetaModelo.AutoSize = true;
            this.etiquetaModelo.Location = new System.Drawing.Point(89, 160);
            this.etiquetaModelo.Name = "etiquetaModelo";
            this.etiquetaModelo.Size = new System.Drawing.Size(53, 16);
            this.etiquetaModelo.TabIndex = 1;
            this.etiquetaModelo.Text = "Modelo";
            // 
            // etiquetaCapacidad
            // 
            this.etiquetaCapacidad.AutoSize = true;
            this.etiquetaCapacidad.Location = new System.Drawing.Point(89, 203);
            this.etiquetaCapacidad.Name = "etiquetaCapacidad";
            this.etiquetaCapacidad.Size = new System.Drawing.Size(74, 16);
            this.etiquetaCapacidad.TabIndex = 2;
            this.etiquetaCapacidad.Text = "Capacidad";
            this.etiquetaCapacidad.Click += new System.EventHandler(this.label3_Click);
            // 
            // etiquetaAtributo1
            // 
            this.etiquetaAtributo1.AutoSize = true;
            this.etiquetaAtributo1.Location = new System.Drawing.Point(89, 244);
            this.etiquetaAtributo1.Name = "etiquetaAtributo1";
            this.etiquetaAtributo1.Size = new System.Drawing.Size(44, 16);
            this.etiquetaAtributo1.TabIndex = 3;
            this.etiquetaAtributo1.Text = "label4";
            // 
            // etiquetaAtributo2
            // 
            this.etiquetaAtributo2.AutoSize = true;
            this.etiquetaAtributo2.Location = new System.Drawing.Point(89, 284);
            this.etiquetaAtributo2.Name = "etiquetaAtributo2";
            this.etiquetaAtributo2.Size = new System.Drawing.Size(44, 16);
            this.etiquetaAtributo2.TabIndex = 4;
            this.etiquetaAtributo2.Text = "label5";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(234, 164);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 22);
            this.textBox2.TabIndex = 6;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(234, 201);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 22);
            this.textBox3.TabIndex = 7;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(234, 242);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(100, 22);
            this.textBox4.TabIndex = 8;
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(234, 282);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(100, 22);
            this.textBox5.TabIndex = 9;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(234, 124);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 22);
            this.textBox1.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(89, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(224, 16);
            this.label1.TabIndex = 10;
            this.label1.Text = "Registro de informacion del vehiculo";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(234, 359);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(110, 23);
            this.button1.TabIndex = 11;
            this.button1.Text = "REGISTRAR";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(92, 359);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(104, 23);
            this.button2.TabIndex = 12;
            this.button2.Text = "< REGRESAR";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // valorObjeto
            // 
            this.valorObjeto.AutoSize = true;
            this.valorObjeto.Location = new System.Drawing.Point(39, 27);
            this.valorObjeto.Name = "valorObjeto";
            this.valorObjeto.Size = new System.Drawing.Size(44, 16);
            this.valorObjeto.TabIndex = 13;
            this.valorObjeto.Text = "label2";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(460, 512);
            this.Controls.Add(this.valorObjeto);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.etiquetaAtributo2);
            this.Controls.Add(this.etiquetaAtributo1);
            this.Controls.Add(this.etiquetaCapacidad);
            this.Controls.Add(this.etiquetaModelo);
            this.Controls.Add(this.etiquetaMarca);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label etiquetaMarca;
        private System.Windows.Forms.Label etiquetaModelo;
        private System.Windows.Forms.Label etiquetaCapacidad;
        private System.Windows.Forms.Label etiquetaAtributo1;
        private System.Windows.Forms.Label etiquetaAtributo2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label valorObjeto;
    }
}