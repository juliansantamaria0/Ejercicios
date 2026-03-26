// Dijkstra
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Dictionary<string, List<(string destino, int costo)>> grafo =
            new Dictionary<string, List<(string destino, int costo)>>();

        grafo["Bodega"] = new List<(string, int)>
        {
            ("Centro", 4),
            ("Norte", 2)
        };

        grafo["Centro"] = new List<(string, int)>
        {
            ("Sur", 5),
            ("Occidente", 10)
        };

        grafo["Norte"] = new List<(string, int)>
        {
            ("Centro", 1),
            ("Oriente", 8)
        };

        grafo["Sur"] = new List<(string, int)>
        {
            ("Entrega", 6)
        };

        grafo["Occidente"] = new List<(string, int)>
        {
            ("Entrega", 2)
        };

        grafo["Oriente"] = new List<(string, int)>
        {
            ("Occidente", 3),
            ("Entrega", 7)
        };

        grafo["Entrega"] = new List<(string, int)>();

        Console.WriteLine("Puntos disponibles:");
        foreach (string punto in grafo.Keys)
            Console.WriteLine("- " + punto);

        Console.Write("\nIngrese el punto de recogida: ");
        string inicio = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Ingrese el punto de entrega: ");
        string fin = Console.ReadLine()?.Trim() ?? "";

        if (!grafo.ContainsKey(inicio) || !grafo.ContainsKey(fin))
        {
            Console.WriteLine("Uno o ambos puntos no existen en el sistema logístico.");
            return;
        }

        (List<string> ruta, int costoTotal) = Dijkstra(grafo, inicio, fin);

        if (ruta.Count == 0)
        {
            Console.WriteLine($"No existe ruta entre {inicio} y {fin}.");
            return;
        }

        Console.WriteLine("\n=== RESULTADO ===");
        Console.WriteLine($"Punto de recogida: {inicio}");
        Console.WriteLine($"Punto de entrega: {fin}");
        Console.WriteLine($"Ruta óptima: {string.Join(" -> ", ruta)}");
        Console.WriteLine($"Costo total estimado: {costoTotal}");
    }

    static (List<string>, int) Dijkstra(
        Dictionary<string, List<(string destino, int costo)>> grafo,
        string inicio,
        string fin)
    {
        Dictionary<string, int> distancias = new Dictionary<string, int>();
        Dictionary<string, string> anteriores = new Dictionary<string, string>();
        HashSet<string> visitados = new HashSet<string>();

        foreach (string nodo in grafo.Keys)
            distancias[nodo] = int.MaxValue;

        distancias[inicio] = 0;

        while (visitados.Count < grafo.Count)
        {
            string actual = null;
            int menorDistancia = int.MaxValue;

            foreach (string nodo in grafo.Keys)
            {
                if (!visitados.Contains(nodo) && distancias[nodo] < menorDistancia)
                {
                    menorDistancia = distancias[nodo];
                    actual = nodo;
                }
            }

            if (actual == null)
                break;

            visitados.Add(actual);

            foreach ((string vecino, int costo) in grafo[actual])
            {
                if (visitados.Contains(vecino))
                    continue;

                if (distancias[actual] == int.MaxValue)
                    continue;

                int nuevaDistancia = distancias[actual] + costo;

                if (nuevaDistancia < distancias[vecino])
                {
                    distancias[vecino] = nuevaDistancia;
                    anteriores[vecino] = actual;
                }
            }
        }

        if (distancias[fin] == int.MaxValue)
            return (new List<string>(), 0);

        List<string> ruta = new List<string>();
        string nodoActual = fin;

        while (nodoActual != null)
        {
            ruta.Add(nodoActual);

            if (anteriores.ContainsKey(nodoActual))
                nodoActual = anteriores[nodoActual];
            else
                nodoActual = null;
        }

        ruta.Reverse();
        return (ruta, distancias[fin]);
    }
}