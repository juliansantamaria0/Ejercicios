// Menú
using System;

class Program
{
    static void Main()
    {
        do
        {
            Console.WriteLine("1. Saludar");
            Console.WriteLine("2. Fecha");
            Console.WriteLine("3. Cuadrado");
            Console.WriteLine("4. Salir");

            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    Console.WriteLine("Hola");
                    break;
                case 2:
                    Console.WriteLine("Fecha simulada: 23/03/2026");
                    break;
                case 3:
                    Console.Write("Ingrese un número: ");
                    int n = int.Parse(Console.ReadLine());
                    Console.WriteLine($"Cuadrado: {n * n}");
                    break;
                case 4:
                    return;
                default:
                    Console.WriteLine("Opción inválida");
                    break;
            }

        } while (true);
    }
}