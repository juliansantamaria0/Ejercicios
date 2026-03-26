// Generar permutaciones de una cadena

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        var resultado = Permutaciones("abc");
        foreach (var p in resultado)
            Console.WriteLine(p);
    }

    static List<string> Permutaciones(string str)
    {
        var resultado = new List<string>();
        Permutar("", str, resultado);
        return resultado;
    }

    static void Permutar(string prefijo, string resto, List<string> resultado)
    {
        if (resto.Length == 0)
        {
            resultado.Add(prefijo);
            return;
        }

        for (int i = 0; i < resto.Length; i++)
        {
            Permutar(prefijo + resto[i], resto.Substring(0, i) + resto.Substring(i + 1), resultado);
        }
    }
}