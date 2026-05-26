 using T2_Arbol;


Arbol a = new Arbol();
a.Insertar(3689, 5 ,"Jose");
a.Insertar(2378, 8, "Mariano");
a.Insertar(4975, 7, "Julio");
a.Insertar(8162, 10,"Maria");
a.Insertar(4763, 8, "Ana");
a.Insertar(5915, 1, "Rosa");
a.Insertar(1584, 11, "Elena");
a.Insertar(5861, 20, "Diego");

a.RecorreInOrden();
Console.WriteLine("InOrden");
Console.WriteLine("===========");
Console.WriteLine("Empleado mas antiguo:");
a.AntiguedadEmpleado();
Console.WriteLine("===========");
a.RecorrerPreOrden();
Console.WriteLine("PreOrden");
Console.WriteLine("===========");


