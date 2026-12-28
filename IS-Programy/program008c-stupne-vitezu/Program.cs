string again = "a";

while (again.ToLower() == "a")
{
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("************ Stupně vítězů ***************");
    Console.WriteLine("******************************************");
    Console.WriteLine("************ Tobiáš Rojík ****************");
    Console.WriteLine("******************************************");
    Console.WriteLine();

    // Zadání počtu generovaných čísel
    Console.Write("Zadejte počet čísel: ");
    int n;
    while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
    {
        Console.Write("Zadejte kladný počet čísel: ");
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

    // Generování náhodných čísel
    int[] myRandNumbs = new int[n];
    Random myRandNumb = new Random();

    Console.WriteLine();
    Console.WriteLine("Náhodná čísla:");
    for (int i = 0; i < n; i++)
    {
        myRandNumbs[i] = (int)myRandNumb.NextInt64(
            lowerBound, (long)upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Bubble sort - sestupné řazení
    for (int i = 0; i < n - 1; i++)
    {
        for (int j = 0; j < n - 1 - i; j++)
        {
            if (myRandNumbs[j] < myRandNumbs[j + 1])
            {
                int tmp = myRandNumbs[j + 1];
                myRandNumbs[j + 1] = myRandNumbs[j];
                myRandNumbs[j] = tmp;
            }
        }
    }

    // Výpis seřazených čísel
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Seřazená čísla (sestupně):");
    for (int i = 0; i < n; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }

    // Vytvoření pole unikátních hodnot
    int[] unikatni = new int[n];
    int pocetUnikatnich = 1;
    unikatni[0] = myRandNumbs[0];

    // Přeskakování opakujících se hodnot
    for (int i = 1; i < n; i++)
    {
        if (myRandNumbs[i] != myRandNumbs[i - 1])
        {
            unikatni[pocetUnikatnich] = myRandNumbs[i];
            pocetUnikatnich++;
        }
    }

    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine($"Počet unikátních hodnot: {pocetUnikatnich}");
    Console.WriteLine();

    if (pocetUnikatnich < 3)
    {
        Console.WriteLine("Nelze vybrat tři různá místa. V poli jsou méně než tři unikátní hodnoty.");
    }
    else
    {
        // Zadání tří různých míst
        int[] mista = new int[3];

        for (int i = 0; i < 3; i++)
        {
            while (true)
            {
                Console.Write($"Zadejte {i + 1}. požadované místo: ");
                int misto;

                if (!int.TryParse(Console.ReadLine(), out misto) || misto < 1)
                {
                    Console.WriteLine("Zadejte přirozené číslo.");
                    continue;
                }

                if (misto > pocetUnikatnich)
                {
                    Console.WriteLine($"Toto místo neexistuje. Zadejte číslo od 1 do {pocetUnikatnich}.");
                    continue;
                }

                // Kontrola, zda místo již nebylo zadáno
                bool opakovane = false;
                for (int j = 0; j < i; j++)
                {
                    if (mista[j] == misto)
                    {
                        opakovane = true;
                    }
                }

                if (opakovane)
                {
                    Console.WriteLine("Toto místo jste již zadali. Vyberte jiné.");
                    continue;
                }

                mista[i] = misto;
                break;
            }
        }

        // Výpis požadovaných míst
        Console.WriteLine();
        Console.WriteLine("=============================");
        Console.WriteLine("Stupně vítězů (unikátní pořadí):");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"{mista[i]}. místo: {unikatni[mista[i] - 1]}");
        }

        Console.WriteLine("=============================");
    }

    // Opakování programu
    Console.WriteLine();
    Console.WriteLine("Pro opakování programu stiskněte klávesu a.");
    Console.WriteLine("Jakoukoliv jinou klávesou program ukončíte.");
    Console.Write("Chcete program spustit znovu? ");
    again = Console.ReadLine() ?? "";
}

Console.WriteLine("Program byl ukončen.");
