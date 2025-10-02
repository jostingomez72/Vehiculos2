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
    public partial class Form2 : Form
    {
        private Form3 ventana1;
        private int tipoObjeto;
        //private String texto;
        
        public Form2(Form3 form3)
        {

            InitializeComponent();
            ventana1 = form3;
            this.StartPosition = FormStartPosition.CenterScreen;


        }
        public void TextoEtiqueta(String texto )
        {
            valorObjeto.Text = texto;
        }

        public void TipoObjeto(int valor) {
            tipoObjeto = valor;
            if (tipoObjeto == 1)
            {
                etiquetaAtributo1.Text = "Propulsion:";
                etiquetaAtributo2.Text = "Material del casco:";
            }
            else if (tipoObjeto == 2)
            {
                etiquetaAtributo1.Text = "Numero de llantas:";
                etiquetaAtributo2.Text = "Combustible:";
            }
            else if(tipoObjeto == 3)
            {
                etiquetaAtributo1.Text = "Envergadura de alas:";
                etiquetaAtributo2.Text = "Altitud maxima:";
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e) // boton para volver a la pagina anterior
        {
            Form3 ventanaTipoVehiculo = new Form3();
            ventanaTipoVehiculo.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e) //boton para registrar
        {
            //leer los valores de las entradas
            //acuatico
            int tipoVehiculo = tipoObjeto;


            switch (tipoVehiculo)
            {
                case 1://acuatico
                    
                    Acuatico acuatico = new Acuatico();
                    //leer entradas
                    acuatico.Modelo = textBox1.Text;
                    acuatico.Marca = textBox2.Text;
                    acuatico.Capacidad = textBox3.Text;
                    acuatico.Propulsion = textBox4.Text;
                    acuatico.MaterialCasco = textBox5.Text;

                    break;
                case 2://terrestre

                    Terrestre terrestre = new Terrestre();
                    terrestre.Modelo = textBox1.Text;
                    terrestre.Marca = textBox2.Text;
                    terrestre.Capacidad = textBox3.Text;
                    terrestre.NumeroLlantas = textBox4.Text;
                    terrestre.TipoCombustible = textBox5.Text;




                    break;
                case 3://aereo
                    Aereo aereo = new Aereo();
                    aereo.Modelo = textBox1.Text;
                    aereo.Marca = textBox2.Text;
                    aereo.Capacidad = textBox3.Text;
                    aereo.EnvergaduraDeAlas = textBox4.Text;
                    aereo.AltitudMaxima = textBox5.Text;

                    break;
            }

            MessageBox.Show("Información registrada correctamente");
            Form3 ventanaMedia = new Form3();
            ventanaMedia.Show();
            this.Hide();



        
        }

        private void tipoObjetoValor_Click(object sender, EventArgs e)
        {
            
        }
    }
}
