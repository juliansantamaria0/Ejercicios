// Consolidador de números
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<int> lista1 = new List<int>();
        List<int> lista2 = new List<int>();

        Console.WriteLine("Ingrese los 5 números de la primera lista:");
        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Número {i}: ");
            lista1.Add(int.Parse(Console.ReadLine()));
        }

        Console.WriteLine("\nIngrese los 5 números de la segunda lista:");
        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Número {i}: ");
            lista2.Add(int.Parse(Console.ReadLine()));
        }

        HashSet<int> unicos = new HashSet<int>(lista1);
        unicos.UnionWith(lista2);

        int repetidosEntreListas = lista1.Intersect(lista2).Count();

        Console.WriteLine("\nPrimera lista:");
        foreach (int numero in lista1)
            Console.WriteLine(numero);

        Console.WriteLine("\nSegunda lista:");
        foreach (int numero in lista2)
            Console.WriteLine(numero);

        Console.WriteLine("\nValores únicos:");
        foreach (int numero in unicos)
            Console.WriteLine(numero);

        Console.WriteLine($"\nCantidad de valores repetidos entre ambas listas: {repetidosEntreListas}");
    }
}