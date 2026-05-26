using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace T2_Arbol
{
    internal class Empleado
    {
        public int Codigo { get; set; }

        public int Antiguedad { get; set; }
       
       public string nombre { get; set; }

        public Empleado(int codigo, int antiguedad ,string nombre)
        {
            this.Codigo = codigo;
            this.nombre = nombre;
            this.Antiguedad = antiguedad;
        }

        public override string? ToString()
        {
            return $"{Codigo}  {Antiguedad+" Años"}  {nombre}\n";
        }
    }
}
