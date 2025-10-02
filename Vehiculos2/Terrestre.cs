using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehiculos2
{
    internal class Terrestre : Vehiculos
    {

        //atributos propios de la clase
        private String numeroLlantas;
        private String tipoCombustible;


        public String NumeroLlantas
        {
            get { return numeroLlantas; }
            set { numeroLlantas = value; }
        }

        public String TipoCombustible
        {
            get { return tipoCombustible; }
            set { tipoCombustible = value; }
        }


        public override string descricpion()
        {
            return "Soy un vehiculo de tipo Terrestre";
        }
        public override string medioDeTransporte()
        {
            return  "Tierra";
        }
    }
}
