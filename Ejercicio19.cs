// Notas
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        var notas = new List<double>();

        double n;
        while ((n = double.Parse(Console.ReadLine())) != -1)
            notas.Add(n);

        Console.WriteLine("Notas registradas:");
        foreach (double nota in notas)
            Console.WriteLine(nota);

        Console.WriteLine($"Promedio: {notas.Average():F2}");
        Console.WriteLine($"Notas >= 3.0: {notas.Count(x => x >= 3.0)}");
    }
}