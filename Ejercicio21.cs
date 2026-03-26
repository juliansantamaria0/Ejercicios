// Palabras únicas con HashSet
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        HashSet<string> palabras = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 1; i <= 8; i++)
        {
            Console.Write($"Ingrese la palabra {i}: ");
            string palabra = Console.ReadLine()?.Trim() ?? string.Empty;
            palabras.Add(palabra);
        }

        Console.WriteLine("\nPalabras únicas ingresadas:");
        foreach (string palabra in palabras)
        {
            Console.WriteLine($"- {palabra}");
        }

        Console.WriteLine($"\nCantidad de palabras únicas: {palabras.Count}");
    }
}