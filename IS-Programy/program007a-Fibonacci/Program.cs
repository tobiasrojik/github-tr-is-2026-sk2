
Console.Clear();

string again = "a";

// .ToLower() převede vstup na malá písmena
// Program pokračuje při zadání "a" i "A"
while (again.ToLower() == "a")
{
    Console.WriteLine();
    Console.Clear();

    Console.WriteLine("******************************************");
    Console.WriteLine("************** Fibonacci *****************");
    Console.WriteLine("******************************************");
    Console.WriteLine("************ Tobiáš Rojík ****************");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");

    // Vstup pro počet generovaných čísel
    Console.Write("Zadejte počet prvků (kladné celé číslo): ");

    int n;

    while (!int.TryParse(Console.ReadLine(), out n) || n <= 0 || n > 93)
    {
        Console.Write("Nezadali jste platné číslo (1–93)! Zadejte počet prvků znovu: ");
    }

    // Generování Fibonacciho posloupnosti podle zadaného počtu prvků

    Console.WriteLine();
    Console.WriteLine("==============================================");

    int pocet = n;

    ulong[] fibonacci = new ulong[pocet];

    // První dva členy posloupnosti
    fibonacci[0] = 0;

    if (pocet > 1)
    {
        fibonacci[1] = 1;
    }

    // Výpočet dalších členů posloupnosti
    for (int i = 2; i < pocet; i++)
    {
        fibonacci[i] = fibonacci[i - 1] + fibonacci[i - 2];
    }

    // Výpis Fibonacciho posloupnosti
    Console.WriteLine($"Fibonacciho posloupnost (počet prvků: {n}):");

    for (int i = 0; i < pocet; i++)
    {
        Console.Write(fibonacci[i]);

        if (i < pocet - 1)
        {
            Console.Write(", ");
        }
    }

    Console.WriteLine();

    Console.WriteLine("==============================================");
    Console.WriteLine();

    // Konec jádra konkrétního algoritmu

    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();

    Console.WriteLine("Pro opakování programu stiskněte klávesu a.");
    Console.WriteLine("Následně potvrďte klávesou Enter.");
    Console.WriteLine("Jakoukoliv jinou klávesou program ukončíte.");

    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");

    again = Console.ReadLine() ?? "";
}

Console.WriteLine();
Console.WriteLine("Program byl ukončen.");
