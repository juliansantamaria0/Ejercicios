// Determinar si dos palabras son anagramas
using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine(EsAnagrama("amor", "roma")); // true
        Console.WriteLine(EsAnagrama("rota", "otra")); // true
        Console.WriteLine(EsAnagrama("otra", "otra")); // false
    }

    static bool EsAnagrama(string a, string b)
    {
        a = a.Replace(" ", "").ToLower();
        b = b.Replace(" ", "").ToLower();

        if (a == b) return false;

        return string.Concat(a.OrderBy(c => c)) == string.Concat(b.OrderBy(c => c));
    }
}