// Estudiantes con HashSet
using System;
using System.Collections.Generic;

class Estudiante
{
    public string Codigo { get; set; }
    public string Nombre { get; set; }

    public override bool Equals(object obj)
    {
        return obj is Estudiante e && Codigo == e.Codigo;
    }

    public override int GetHashCode()
    {
        return Codigo.GetHashCode();
    }
}

class Program
{
    static void Main()
    {
        HashSet<Estudiante> estudiantes = new HashSet<Estudiante>();

        while (true)
        {
            Console.Write("Ingrese código (o salir): ");
            string codigo = Console.ReadLine();

            if (codigo.ToLower() == "salir")
                break;

            Console.Write("Ingrese nombre: ");
            string nombre = Console.ReadLine();

            Estudiante estudiante = new Estudiante { Codigo = codigo, Nombre = nombre };

            if (estudiantes.Add(estudiante))
                Console.WriteLine("Estudiante agregado correctamente.\n");
            else
                Console.WriteLine("El estudiante ya está registrado.\n");
        }

        Console.WriteLine("Estudiantes registrados:");
        foreach (var e in estudiantes)
            Console.WriteLine($"- Código: {e.Codigo} | Nombre: {e.Nombre}");
    }
}