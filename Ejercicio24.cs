// Inventario simple con ArrayList

using System;
using System.Collections;

class Program
{
    static void Main()
    {
        ArrayList productos = new ArrayList();

        while (true)
        {
            Console.Write("Ingrese un producto (o 'salir'): ");
            string producto = Console.ReadLine()?.Trim() ?? string.Empty;

            if (producto.Equals("salir", StringComparison.OrdinalIgnoreCase))
                break;

            productos.Add(producto);
        }

        Console.WriteLine("\nProductos registrados:");
        foreach (object producto in productos)
        {
            Console.WriteLine($"- {producto}");
        }
    }
}