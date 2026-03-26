// Lista de nombres
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var nombres = new List<string>();

        for (int i = 0; i < 5; i++)
            nombres.Add(Console.ReadLine());

        string buscar = Console.ReadLine();
        Console.WriteLine(nombres.Contains(buscar));
    }
}