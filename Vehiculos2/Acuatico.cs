using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehiculos2
{
    internal class Acuatico : Vehiculos
    {
        //atributos propios de la clase
        private String propulsion;
        private String materialCasco;

        public String Propulsion
        {
            get { return propulsion; }
            set { propulsion = value; }
        }
        public String MaterialCasco
        {
            get { return materialCasco; }
            set { materialCasco = value; }
        }
        //metodos heredados
        public override string descricpion()
        {
            return "Soy un vehiculo de tipo acuatico";
        }
        public override string medioDeTransporte()
        {
            return  "Agua";
        }
    }
}
