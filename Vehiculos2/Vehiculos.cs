using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehiculos2
{
    internal abstract class Vehiculos
    {
        //definimos los atributos
        private String modelo;
        private String marca;
        private String capacidad;

        
        //definir metodos get y set por atributo

        public String Modelo {
            get { return modelo; }
            set { modelo = value; }
        }
        public String Marca
        {
            get { return marca; }
            set { marca = value; }
        }
        public String Capacidad
        {
            get { return capacidad; }
            set { capacidad = value; }
        }


        public abstract String descricpion();
        public abstract String medioDeTransporte();

    }
}
