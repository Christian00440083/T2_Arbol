using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace T2_Arbol
{
    internal class Arbol
    {
         private NodoP Raiz { get; set; }

         public void Insertar(int codigo, int antiguedad,string nombre)
         {
             Raiz = InsertarRecursivo(Raiz, codigo, antiguedad, nombre);
         }
         private NodoP InsertarRecursivo(NodoP r, int codigo, int antiguedad,string nombre)
         {
             if (r == null)
             {
                 Empleado e = new Empleado(codigo, antiguedad,nombre);
                 return new NodoP(e);
             }
             else if (antiguedad < r.empleado.Antiguedad)
             {
                 r.Izq = InsertarRecursivo(r.Izq, codigo, antiguedad, nombre);
             }
             else if (antiguedad > r.empleado.Antiguedad)
             {
                 r.Der = InsertarRecursivo(r.Der, codigo, antiguedad, nombre);
             }
             return r;
         }


         public void RecorreInOrden()
         {
             RecorrerInOrdenRec(Raiz);
         }
         private void RecorrerInOrdenRec(NodoP r)
         {
             if (r != null)
             {
                 Console.Write(r.empleado + " ");
                 RecorrerInOrdenRec(r.Der);
                 RecorrerInOrdenRec(r.Izq);

             }
         }




         public void RecorrerPreOrden()
         {
             RecorrerPreOrdenRec(Raiz);
         }
         private void RecorrerPreOrdenRec(NodoP r)
         {
             if (r != null)
             {
                 Console.Write(r.empleado + " ");
                 RecorrerPreOrdenRec(r.Izq);
                 RecorrerPreOrdenRec(r.Der);
             }
         }

         public void AntiguedadEmpleado()
         {
             MayorLeonRec(Raiz);
         }
         private bool MayorLeonRec(NodoP r)
         {
             if (r != null)
             {
                 bool d = MayorLeonRec(r.Der);
                 if (d)
                 {
                     Console.Write(r.empleado + " ");
                 }
                 return false;
                 MayorLeonRec(r.Izq);
             }
             return true;
         }


      





    }
}
