// Verificar signos de agrupamiento equilibrados

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine(SimbEquilibrados("[1+x+3*(y-5)]")); // -1
        Console.WriteLine(SimbEquilibrados("[1+x)"));         // 4
        Console.WriteLine(SimbEquilibrados("}1+x"));          // 0
    }

    static int SimbEquilibrados(string texto)
    {
        Stack<char> pila = new Stack<char>();

        for (int i = 0; i < texto.Length; i++)
        {
            char c = texto[i];

            if (c == '(' || c == '[' || c == '{')
                pila.Push(c);
            else if (c == ')' || c == ']' || c == '}')
            {
                if (pila.Count == 0) return i;

                char ultimo = pila.Pop();

                if ((c == ')' && ultimo != '(') ||
                    (c == ']' && ultimo != '[') ||
                    (c == '}' && ultimo != '{'))
                    return i;
            }
        }

        return pila.Count == 0 ? -1 : texto.Length;
    }
}