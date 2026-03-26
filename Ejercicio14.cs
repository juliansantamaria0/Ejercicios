// Suma hasta 0
using System;

class Program
{
    static void Main()
    {
        int suma = 0;
        int n;

        do
        {
            Console.Write("Ingrese un número: ");
            n = int.Parse(Console.ReadLine());
            suma += n;
        } while (n != 0);

        Console.WriteLine($"Suma: {suma}");
    }
}