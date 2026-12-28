string again = "a";

while (again.ToLower() == "a")
{
    Console.Clear();

    Console.WriteLine("******************************************");
    Console.WriteLine("*********** Kombinovaná úloha ************");
    Console.WriteLine("******************************************");
    Console.WriteLine("************ Tobiáš Rojík ****************");
    Console.WriteLine("******************************************");
    Console.WriteLine();

    // Zadání počtu generovaných čísel
    Console.Write("Zadejte počet čísel: ");
    int n;
    while (!int.TryParse(Console.ReadLine(), out n) || n < 2)
    {
        Console.Write("Zadejte počet čísel alespoň 2: ");
    }

    // Zadání dolní meze
    Console.Write("Zadejte dolní mez: ");
    int lowerBound;
    while (!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Zadejte celé číslo: ");
    }

    // Zadání horní meze
    Console.Write("Zadejte horní mez: ");
    int upperBound;
    while (!int.TryParse(Console.ReadLine(), out upperBound)
           || upperBound < lowerBound)
    {
        Console.Write("Zadejte platnou horní mez: ");
    }

    // Vytvoření pole a generátoru náhodných čísel
    int[] myRandNumbs = new int[n];
    Random myRandNumb = new Random();

    // Generování a výpis náhodných čísel
    Console.WriteLine();
    Console.WriteLine("Náhodná čísla:");
    for (int i = 0; i < n; i++)
    {
        myRandNumbs[i] = (int)myRandNumb.NextInt64(
            lowerBound, (long)upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Počítadla porovnání a výměn
    long numberCompare = 0;
    long numberChange = 0;

    // Seřazení čísel pomocí Bubble sort - sestupně
    for (int i = 0; i < n - 1; i++)
    {
        for (int j = 0; j < n - 1 - i; j++)
        {
            numberCompare++;
            if (myRandNumbs[j] < myRandNumbs[j + 1])
            {
                int tmp = myRandNumbs[j + 1];
                myRandNumbs[j + 1] = myRandNumbs[j];
                myRandNumbs[j] = tmp;
                numberChange++;
            }
        }
    }

    // Výpis seřazených čísel
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Seřazená čísla pomocí metody Bubble sort:");
    for (int i = 0; i < n; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Hledání druhého největšího čísla
    int druheNejvetsi = 0;
    bool nalezeno = false;
    for (int i = 1; i < n; i++)
    {
        if (myRandNumbs[i] < myRandNumbs[0])
        {
            druheNejvetsi = myRandNumbs[i];
            nalezeno = true;
            break;
        }
    }

    Console.WriteLine();
    Console.WriteLine();

    if (nalezeno)
    {
        Console.WriteLine($"Druhé největší číslo je {druheNejvetsi}.");
        if (druheNejvetsi > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Obrazec:");

            // Vykreslení obrazce
            for (int i = 0; i < druheNejvetsi; i++)
            {
                for (int j = 0; j < druheNejvetsi; j++)
                {
                    if (i < 2 || i >= druheNejvetsi - 2
                        || j == 0 || j == druheNejvetsi - 1)
                    {
                        Console.Write("*");
                    }
                    else
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
        }
        else
        {
            Console.WriteLine("Obrazec nelze vykreslit.");
        }
    }
    else
    {
        Console.WriteLine("Druhé největší číslo neexistuje.");
    }

    // Analýza algoritmu
    Console.WriteLine();
    Console.WriteLine("==========================================");
    Console.WriteLine($"Počet porovnání: {numberCompare}");
    Console.WriteLine($"Počet výměn: {numberChange}");
    Console.WriteLine("==========================================");

    // Opakování programu
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a.");
    Console.WriteLine("Jakoukoliv jinou klávesou program ukončíte.");
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}

Console.WriteLine("Program byl ukončen.");
