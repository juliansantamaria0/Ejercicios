// Control de acceso con HashSet

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        HashSet<string> codigos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"Ingrese el código {i}: ");
            string codigo = Console.ReadLine()?.Trim() ?? string.Empty;

            if (codigos.Add(codigo))
                Console.WriteLine("Código registrado correctamente.\n");
            else
                Console.WriteLine("Ese código ya había sido registrado.\n");
        }

        Console.WriteLine("Códigos almacenados:");
        foreach (string codigo in codigos)
        {
            Console.WriteLine($"- {codigo}");
        }
    }
}