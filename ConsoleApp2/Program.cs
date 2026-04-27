using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Epizod
{
    public string Datum;
    public string Cim;
    public string EpKod;
    public int Hossz;
    public bool Latta;
}

class Program
{
    static void Main()
    {
        string[] sorok = File.ReadAllLines("lista.txt");
        List<Epizod> lista = new List<Epizod>();

        // Beolvasás (5 sor = 1 rekord)
        for (int i = 0; i < sorok.Length; i += 5)
        {
            lista.Add(new Epizod
            {
                Datum = sorok[i],
                Cim = sorok[i + 1],
                EpKod = sorok[i + 2],
                Hossz = int.Parse(sorok[i + 3]),
                Latta = sorok[i + 4] == "1"
            });
        }

        // 2. feladat
        Console.WriteLine("2. feladat");
        Console.WriteLine($"Epizódok száma: {lista.Count}");

        // 3. feladat
        Console.WriteLine("\n3. feladat");
        int latott = lista.Count(x => x.Latta);
        double szazalek = latott * 100.0 / lista.Count;
        Console.WriteLine($"Megtekintett epizódok aránya: {szazalek:F2}%");

        // 4. feladat
        Console.WriteLine("\n4. feladat");
        int osszPerc = lista.Where(x => x.Latta).Sum(x => x.Hossz);

        int nap = osszPerc / (24 * 60);
        int ora = (osszPerc % (24 * 60)) / 60;
        int perc = osszPerc % 60;

        Console.WriteLine($"Megtekintési idő: {nap} nap {ora} óra {perc} perc");

        // 5. feladat
        Console.WriteLine("\n5. feladat");
        Console.Write("Adj meg egy dátumot (pl. 2017.10.11): ");
        string datum = Console.ReadLine();

        var aznapi = lista
            .Where(x => x.Datum == datum && x.Latta);

        foreach (var ep in aznapi)
        {
            Console.WriteLine($"{ep.Cim} {ep.EpKod}");
        }

        // 6. feladat
        Console.WriteLine("\n6. feladat (példa):");
        Console.WriteLine(Hetnapja(2017, 10, 11)); // teszt

        // 7. feladat
        Console.WriteLine("\n7. feladat");
        Console.Write("Napok (pl. hétfő,szerda): ");
        var napok = Console.ReadLine().Split(',');

        var sorozatok = lista
            .Where(x => x.Latta && x.Datum != "NI")
            .Where(x =>
            {
                var d = x.Datum.Split('.');
                string napNev = Hetnapja(
                    int.Parse(d[0]),
                    int.Parse(d[1]),
                    int.Parse(d[2])
                );
                return napok.Contains(napNev);
            })
            .Select(x => x.Cim)
            .Distinct();

        foreach (var cim in sorozatok)
        {
            Console.WriteLine(cim);
        }

        // 8. feladat
        Console.WriteLine("\n8. feladat");

        var stat = lista
            .Where(x => x.Datum != "NI")
            .GroupBy(x => x.Cim)
            .Select(g => $"{g.Key} {g.Count()}");

        File.WriteAllLines("summa.txt", stat);

        Console.WriteLine("summa.txt elkészült.");
    }

    // 6. feladat függvény
    static string Hetnapja(int ev, int ho, int nap)
    {
        int[] honapok = { 0, 3, 2, 5, 0, 3, 5, 1, 4, 6, 2, 4 };
        if (ho < 3) ev--;

        int napIndex = (ev + ev / 4 - ev / 100 + ev / 400 + honapok[ho - 1] + nap) % 7;

        string[] napok = {
            "vasárnap", "hétfő", "kedd",
            "szerda", "csütörtök", "péntek", "szombat"
        };

        return napok[napIndex];
    }
}