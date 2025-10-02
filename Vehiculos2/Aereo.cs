using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehiculos2
{
    internal class Aereo : Vehiculos
    {
        //atributos propios de la clase
        private String altitudMaxima;
        private String envergaduraDeAlas;


        public String AltitudMaxima
        {
            get { return altitudMaxima; }
            set { altitudMaxima = value; }
        }
        public String EnvergaduraDeAlas
        {
            get { return envergaduraDeAlas; }
            set { envergaduraDeAlas = value; }
        }


        public override string descricpion()
        {
            return "Soy un vehiculo de tipo Aereo";
        }
        public override string medioDeTransporte()
        {
           return "Aire";
        }
    }
}
