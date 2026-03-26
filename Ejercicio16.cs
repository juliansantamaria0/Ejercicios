// Mayor, menor y promedio

using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var lista = new List<int>();

        for (int i = 0; i < 8; i++)
            lista.Add(int.Parse(Console.ReadLine()));

        Console.WriteLine($"Mayor: {lista.Max()}");
        Console.WriteLine($"Menor: {lista.Min()}");
        Console.WriteLine($"Promedio: {lista.Average()}");
    }
}