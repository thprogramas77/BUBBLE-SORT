using BubbleSort;
using System;

class Program
{
    static void Main()
    {
        string[] nomes = { "Monike", "Sabrina", "Nicoly", "Maria", "Daniela" };

        Console.WriteLine("\nOriginal:");
        foreach (var nome in nomes)
            Console.Write($"[{nome}]");
        Console.WriteLine();

        
        BubbleSortOrder.Sort(nomes, ascending: true);
        Console.WriteLine("\nOrdenado crescente:");
        foreach (var nome in nomes)
            Console.Write($"[{nome}]");
        Console.WriteLine();

        
        BubbleSortOrder.Sort(nomes, ascending: false);
        Console.WriteLine("\nOrdenado decrescente:");
        foreach (var nome in nomes)
            Console.Write($"[{nome}]");
        Console.WriteLine();
    }
}
