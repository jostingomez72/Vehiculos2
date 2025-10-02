using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vehiculos2
{
    public partial class Form3 : Form
    {
        private Form1 ventana1;
        public Form3()
        {

            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked) //seleccionar vehiculo de tipo acuatico
            {
                Form2 ventana3 = new Form2(this); 
                ventana3.Show();
                this.Hide();
                
                ventana3.TextoEtiqueta("Acuatico");
                ventana3.TipoObjeto(1);

            }

            else if (radioButton2.Checked)//seleccionar vehiculo de tipo terrestre
            {
                Form2 ventana3 = new Form2(this);
                ventana3.Show();
                this.Hide();
                ventana3.TextoEtiqueta("Terrestre");
                ventana3.TipoObjeto(2);
            }
            else if (radioButton3.Checked) //seleccionar vehiculo de tipo aereo
            {
                Form2 ventana3 = new Form2(this);
                ventana3.Show();
                this.Hide();
                ventana3.TextoEtiqueta("Aereo");
                ventana3.TipoObjeto(3);
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
             
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {

            Form1 ventanaPrincipal = new Form1();
            ventanaPrincipal.Show();
            this.Hide();
            
        }

        //retornar valor para saber el tipo de objeto a crear

        public static int tipoObjeto(int valor)
        {
            return valor;
        }
    }
}
