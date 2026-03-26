// Filtrar múltiplos de 3 en una lista
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numeros = new List<int>();
        List<int> multiplosDe3 = new List<int>();

        for (int i = 1; i <= 15; i++)
        {
            Console.Write($"Ingrese el número {i}: ");
            int numero = int.Parse(Console.ReadLine());
            numeros.Add(numero);

            if (numero % 3 == 0)
                multiplosDe3.Add(numero);
        }

        Console.WriteLine("\nLista completa:");
        foreach (int numero in numeros)
        {
            Console.WriteLine(numero);
        }

        Console.WriteLine("\nMúltiplos de 3:");
        foreach (int numero in multiplosDe3)
        {
            Console.WriteLine(numero);
        }
    }
}