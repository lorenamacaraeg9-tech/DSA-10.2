
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        string[] names1 = {
            "mahesh", "sabnis", "manish",
            "sharma", "saket", "karnik"
        };

        string[] names2 = {
            "suprotim", "agarwal", "vikram",
            "pendse", "mahesh", "mitkari"
        };

        HashSet<string> hSetN1 = new HashSet<string>(names1);
        HashSet<string> hSetN2 = new HashSet<string>(names2);

        Console.WriteLine("Data in First HashSet:");
        foreach (var n in hSetN1)
        {
            Console.WriteLine(n);
        }

        Console.WriteLine("\nData in Second HashSet:");
        foreach (var n in hSetN2)
        {
            Console.WriteLine(n);
        }

        // UNION
        var union = hSetN1.Union(hSetN2).ToHashSet();

        Console.WriteLine("\nUNION:");
        foreach (var n in union)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("Number of items: " + union.Count);

        // INTERSECTION
        var intersection = hSetN1.Intersect(hSetN2).ToHashSet();

        Console.WriteLine("\nINTERSECTION:");
        foreach (var n in intersection)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("Number of items: " + intersection.Count);

        // DIFFERENCE
        var difference = hSetN1.Except(hSetN2).ToHashSet();

        Console.WriteLine("\nDIFFERENCE:");
        foreach (var n in difference)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("Number of items: " + difference.Count);

        // SYMMETRIC DIFFERENCE
        var symmetric = hSetN1
            .Except(hSetN2)
            .Union(hSetN2.Except(hSetN1))
            .ToHashSet();

        Console.WriteLine("\nSYMMETRIC DIFFERENCE:");
        foreach (var n in symmetric)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("Number of items: " + symmetric.Count);
    }
}
