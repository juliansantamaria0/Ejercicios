// Registro de correos sin repetidos
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        HashSet<string> correos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        while (true)
        {
            Console.Write("Ingrese un correo (o 'salir'): ");
            string correo = Console.ReadLine()?.Trim() ?? string.Empty;

            if (correo.Equals("salir", StringComparison.OrdinalIgnoreCase))
                break;

            if (correos.Add(correo))
                Console.WriteLine("Correo agregado correctamente.\n");
            else
                Console.WriteLine("Ese correo ya estaba registrado.\n");
        }

        Console.WriteLine("Correos registrados:");
        foreach (string correo in correos)
        {
            Console.WriteLine($"- {correo}");
        }
    }
}