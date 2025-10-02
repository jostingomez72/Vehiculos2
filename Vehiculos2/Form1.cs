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
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void botonAceptar_Click(object sender, EventArgs e)
        {


            if (BotonAcuatico.Checked)
            {
                //instancia de clase de la form2
                Form3 ventana3 = new Form3(); // pasamos referencia de Form1
                ventana3.Show();
                this.Hide(); // oculta Form1 sin cerrarlo
            }
            else if (botonTerrestre.Checked)
            {
                //pitote

            }
            else if (botonAereo.Checked)
            {
                this.Close();

            }



            



        }

        //botones del chexbox

        //BOTON QUE PERMITE REGISTRAR UN VEHICULO
        private void BotonAcuatico_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void botonTerrestre_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void botonAereo_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
