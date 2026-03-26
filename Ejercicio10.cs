// Correos únicos con HashSet

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var correos = new HashSet<string>();
        string input;

        while (true)
        {
            Console.Write("Ingrese correo: ");
            input = Console.ReadLine();

            if (input == "salir") break;

            if (correos.Add(input))
                Console.WriteLine("Agregado");
            else
                Console.WriteLine("Ya existe");
        }

        Console.WriteLine("\nCorreos registrados:");
        foreach (var c in correos)
            Console.WriteLine(c);
    }
}