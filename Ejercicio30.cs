// Gestión de edades
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<int> edades = new List<int>();

        while (true)
        {
            Console.Write("Ingrese una edad (-1 para terminar): ");
            int edad = int.Parse(Console.ReadLine());

            if (edad == -1)
                break;

            edades.Add(edad);
        }

        if (edades.Count == 0)
        {
            Console.WriteLine("No se registraron edades.");
            return;
        }

        int mayores = 0;
        int menores = 0;

        foreach (int edad in edades)
        {
            if (edad >= 18)
                mayores++;
            else
                menores++;
        }

        Console.WriteLine($"\nCantidad de edades registradas: {edades.Count}");
        Console.WriteLine($"Promedio: {edades.Average():F2}");
        Console.WriteLine($"Mayores de edad: {mayores}");
        Console.WriteLine($"Menores de edad: {menores}");
    }
}