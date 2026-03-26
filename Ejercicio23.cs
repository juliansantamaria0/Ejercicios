// Números repetidos y únicos

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numeros = new List<int>();

        for (int i = 1; i <= 12; i++)
        {
            Console.Write($"Ingrese el número {i}: ");
            numeros.Add(int.Parse(Console.ReadLine()));
        }

        HashSet<int> unicos = new HashSet<int>(numeros);

        Console.WriteLine("\nNúmeros ingresados:");
        foreach (int numero in numeros)
        {
            Console.WriteLine(numero);
        }

        Console.WriteLine("\nNúmeros únicos:");
        foreach (int numero in unicos)
        {
            Console.WriteLine(numero);
        }

        Console.WriteLine($"\nCantidad de números únicos: {unicos.Count}");
    }
}