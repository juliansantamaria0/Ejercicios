// Lista de compras con menú

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> productos = new List<string>();
        int opcion;

        do
        {
            Console.WriteLine("\n1. Agregar producto");
            Console.WriteLine("2. Mostrar productos");
            Console.WriteLine("3. Eliminar producto por nombre");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese el nombre del producto: ");
                    string producto = Console.ReadLine()?.Trim() ?? string.Empty;
                    productos.Add(producto);
                    Console.WriteLine("Producto agregado.");
                    break;

                case 2:
                    Console.WriteLine("\nLista de compras:");
                    if (productos.Count == 0)
                    {
                        Console.WriteLine("No hay productos registrados.");
                    }
                    else
                    {
                        foreach (string item in productos)
                        {
                            Console.WriteLine($"- {item}");
                        }
                    }
                    break;

                case 3:
                    Console.Write("Ingrese el producto a eliminar: ");
                    string eliminar = Console.ReadLine()?.Trim() ?? string.Empty;
                    if (productos.Remove(eliminar))
                        Console.WriteLine("Producto eliminado.");
                    else
                        Console.WriteLine("Ese producto no existe en la lista.");
                    break;

                case 4:
                    Console.WriteLine("Saliendo...");
                    break;

                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

        } while (opcion != 4);
    }
}