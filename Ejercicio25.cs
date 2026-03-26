// ArrayList con mezcla de tipos
using System;
using System.Collections;

class Program
{
    static void Main()
    {
        ArrayList datos = new ArrayList();
        datos.Add("Laura");
        datos.Add(25);
        datos.Add(1.68);
        datos.Add(true);

        Console.WriteLine("Contenido del ArrayList:\n");
        foreach (object dato in datos)
        {
            Console.WriteLine($"Valor: {dato} | Tipo: {dato.GetType().Name}");
        }
    }
}