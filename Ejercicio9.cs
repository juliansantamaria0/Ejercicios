// Sistema de conciliación
using System;
using System.Collections.Generic;
using System.Linq;

class Participante
{
    public string Documento { get; set; }
    public string Nombre { get; set; }
    public string Email { get; set; }

    public Participante(string documento, string nombre, string email)
    {
        Documento = documento.Trim();
        Nombre = nombre.Trim();
        Email = email.Trim().ToLower();
    }

    public override string ToString()
    {
        return $"{Nombre} ({Documento}) - {Email}";
    }
}

class Taller
{
    public string Nombre { get; set; }
    public string Horario { get; set; }
    public int CupoMaximo { get; set; }
    public List<Participante> Inscritos { get; set; }

    public Taller(string nombre, string horario, int cupoMaximo)
    {
        Nombre = nombre;
        Horario = horario;
        CupoMaximo = cupoMaximo;
        Inscritos = new List<Participante>();
    }
}

class Program
{
    static void Main()
    {
        List<Participante> preregistro = new List<Participante>();
        List<Participante> manual = new List<Participante>();
        List<Participante> vip = new List<Participante>();
        List<Participante> blacklist = new List<Participante>();
        List<Participante> checkin = new List<Participante>();

        List<Taller> talleres = new List<Taller>
        {
            new Taller("C# Basico", "08:00", 2),
            new Taller("POO", "08:00", 2),
            new Taller("Estructuras", "10:00", 2)
        };

        // ================= CARGA =================
        Console.WriteLine("=== PREREGISTRO ===");
        Cargar(preregistro);

        Console.WriteLine("\n=== REGISTRO MANUAL ===");
        Cargar(manual);

        Console.WriteLine("\n=== INVITADOS VIP ===");
        Cargar(vip);

        Console.WriteLine("\n=== LISTA NEGRA ===");
        Cargar(blacklist);

        // ================= CONSOLIDACIÓN =================
        List<Participante> consolidados = new List<Participante>();
        List<string> duplicados = new List<string>();

        AgregarSinDuplicados(consolidados, preregistro, duplicados, "Preregistro");
        AgregarSinDuplicados(consolidados, manual, duplicados, "Manual");
        AgregarSinDuplicados(consolidados, vip, duplicados, "VIP");

        List<Participante> autorizados = consolidados
            .Where(p => !Existe(blacklist, p))
            .ToList();

        // ================= CHECK-IN =================
        Console.WriteLine("\n=== CHECK-IN ===");
        Cargar(checkin);

        List<Participante> noAutorizados = checkin
            .Where(c => !Existe(autorizados, c))
            .ToList();

        List<Participante> ausentes = autorizados
            .Where(a => !Existe(checkin, a))
            .ToList();

        // ================= INSCRIPCIONES =================
        Console.WriteLine("\n=== INSCRIPCIÓN A TALLERES ===");

        while (true)
        {
            Console.Write("\nDocumento (o 'salir'): ");
            string doc = Console.ReadLine().Trim();

            if (doc.ToLower() == "salir")
                break;

            Participante p = autorizados.FirstOrDefault(x => x.Documento == doc);

            if (p == null)
            {
                Console.WriteLine("No autorizado.");
                continue;
            }

            MostrarTalleres(talleres);

            Console.Write("Seleccione taller: ");
            int op;

            if (!int.TryParse(Console.ReadLine(), out op) || op < 1 || op > talleres.Count)
            {
                Console.WriteLine("Opción inválida.");
                continue;
            }

            Inscribir(talleres, talleres[op - 1], p);
        }

        // ================= REPORTE =================
        Console.WriteLine("\n===== REPORTE =====");

        Console.WriteLine($"Autorizados: {autorizados.Count}");
        Console.WriteLine($"Check-in: {checkin.Count}");
        Console.WriteLine($"No autorizados: {noAutorizados.Count}");
        Console.WriteLine($"Ausentes: {ausentes.Count}");

        Console.WriteLine("\n--- DUPLICADOS ---");
        duplicados.ForEach(d => Console.WriteLine("- " + d));

        MostrarLista("\nNO AUTORIZADOS", noAutorizados);
        MostrarLista("\nAUSENTES", ausentes);

        Console.WriteLine("\n--- TALLERES ---");
        foreach (var t in talleres)
        {
            Console.WriteLine($"\n{t.Nombre} ({t.Horario}) {t.Inscritos.Count}/{t.CupoMaximo}");
            if (t.Inscritos.Count == 0)
                Console.WriteLine("Sin inscritos");
            else
                t.Inscritos.ForEach(p => Console.WriteLine("- " + p.Nombre));
        }
    }

    // ================= MÉTODOS =================

    static void Cargar(List<Participante> lista)
    {
        Console.Write("Cantidad: ");
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            Console.Write("\nDocumento: ");
            string doc = Console.ReadLine();

            Console.Write("Nombre: ");
            string nom = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            lista.Add(new Participante(doc, nom, email));
        }
    }

    static void AgregarSinDuplicados(List<Participante> destino, List<Participante> fuente, List<string> duplicados, string origen)
    {
        foreach (var p in fuente)
        {
            if (Existe(destino, p))
                duplicados.Add($"{p.Nombre} duplicado en {origen}");
            else
                destino.Add(p);
        }
    }

    static bool Existe(List<Participante> lista, Participante p)
    {
        return lista.Any(x =>
            x.Documento == p.Documento ||
            x.Email == p.Email);
    }

    static void Inscribir(List<Taller> talleres, Taller taller, Participante p)
    {
        if (taller.Inscritos.Any(x => x.Documento == p.Documento))
        {
            Console.WriteLine("Ya inscrito.");
            return;
        }

        if (taller.Inscritos.Count >= taller.CupoMaximo)
        {
            Console.WriteLine("Cupo lleno.");
            return;
        }

        foreach (var t in talleres)
        {
            if (t != taller &&
                t.Horario == taller.Horario &&
                t.Inscritos.Any(x => x.Documento == p.Documento))
            {
                Console.WriteLine("Cruce de horario.");
                return;
            }
        }

        taller.Inscritos.Add(p);
        Console.WriteLine("Inscripción exitosa.");
    }

    static void MostrarLista(string titulo, List<Participante> lista)
    {
        Console.WriteLine(titulo);
        if (lista.Count == 0)
        {
            Console.WriteLine("Ninguno");
            return;
        }

        lista.ForEach(p => Console.WriteLine("- " + p));
    }

    static void MostrarTalleres(List<Taller> talleres)
    {
        Console.WriteLine("\nTalleres:");
        for (int i = 0; i < talleres.Count; i++)
        {
            var t = talleres[i];
            Console.WriteLine($"{i + 1}. {t.Nombre} - {t.Horario} ({t.Inscritos.Count}/{t.CupoMaximo})");
        }
    }
}