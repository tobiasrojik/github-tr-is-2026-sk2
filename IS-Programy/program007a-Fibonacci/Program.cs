Console.Clear();
string again = "a";
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A"
while(again.ToLower() == "a" )
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("**** Generátor - max a min + obrazec *****");
    Console.WriteLine("******************************************");
    Console.WriteLine("************ Tobiáš Rojík ****************");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");

    // Vstup pro počet generovaných čísel
    Console.Write("Zadejte počet prvku (kladné celé číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n<=0 )
    {
        Console.Write("Nezadali jste celé kladné celé číslo! Zadejte počet prvku znovu: ");
    }

     // Generování Fibonacciho posloupnosti podle hodnoty maxima

    Console.WriteLine();
    Console.WriteLine("==============================================");

    if (max <= 0)
    {
        Console.WriteLine("Pro nekladný počet prvků nelze Fibonacciho posloupnost vygenerovat.");
    }
    else
    {
        int pocet = max;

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
        Console.WriteLine($"Fibonacciho posloupnost (počet prvků: {max}):");

        for (int i = 0; i < pocet; i++)
        {
            Console.Write(fibonacci[i]);

            if (i < pocet - 1)
            {
                Console.Write(", ");
            }
        }

        Console.WriteLine();
    }

    Console.WriteLine("==============================================");
    Console.WriteLine();


    // Konec jádra konkrétního algoritmu


    // Dotaz směrem k uživateli na opakování
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a. Následně potvrďte klávesou Enter. ");
    Console.WriteLine("Jakokouli jinou klávesou program ukončíte.");
    Console.WriteLine();
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";

}   