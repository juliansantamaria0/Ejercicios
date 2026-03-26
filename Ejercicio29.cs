// Detectar duplicados en nombres
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> nombres = new List<string>();
        HashSet<string> vistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        HashSet<string> duplicados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Ingrese el nombre {i}: ");
            string nombre = Console.ReadLine()?.Trim() ?? string.Empty;
            nombres.Add(nombre);

            if (!vistos.Add(nombre))
                duplicados.Add(nombre);
        }

        Console.WriteLine("\nNombres ingresados:");
        foreach (string nombre in nombres)
        {
            Console.WriteLine($"- {nombre}");
        }

        Console.WriteLine("\nNombres duplicados:");
        if (duplicados.Count == 0)
        {
            Console.WriteLine("No hubo nombres repetidos.");
        }
        else
        {
            foreach (string nombre in duplicados)
            {
                Console.WriteLine($"- {nombre}");
            }
        }
    }
}