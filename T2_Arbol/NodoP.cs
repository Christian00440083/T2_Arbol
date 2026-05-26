using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T2_Arbol
{
    internal class NodoP
    {
        public Empleado empleado { get; set; }
        public NodoP Izq { get; set; }
        public NodoP Der { get; set; }
        public NodoP(Empleado empleado)
        {
            this.empleado = empleado;
            this.Izq = null;
            this.Der = null;
        }
    }
}
