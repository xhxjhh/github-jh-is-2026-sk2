Console.Clear();
string again = "a";
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A"
while(again.ToLower() == "a" )
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("**** Generátor pseudonáhodných čísel *****");
    Console.WriteLine("***** 009a - stupně vítězů ***************");
    Console.WriteLine("******************************************");
    Console.WriteLine("************** Jan Havlíček ***************");
    Console.WriteLine("******************************************");
    Console.WriteLine("******************************************");

    // Vstup pro počet generovaných čísel
    Console.Write("Zadejte počet generovaných (kladné celé číslo): ");
    int n;
    while(!int.TryParse(Console.ReadLine(), out n) || n<=0 )
    {
        Console.Write("Nezadali jste celé kladné celé číslo! Zadejte počet čísel znovu: ");
    }

    // Vstup pro dolní mez
    Console.Write("Zadejte dolní mez (celé číslo): ");
    int lowerBound;
    while(!int.TryParse(Console.ReadLine(), out lowerBound))
    {
        Console.Write("Nezadali jste celé číslo! Zadejte dolní mez znovu: ");
    }

    // Vstup pro horní mez
    Console.Write("Zadejte horní mez (celé číslo větší nebo rovno hodnotě pro dolní mez): ");
    int upperBound;
    while(!int.TryParse(Console.ReadLine(), out upperBound) || upperBound < lowerBound)
    {
        Console.Write("Nezadali jste celé číslo nebo je horní mez menší než dolní mez! Zadejte horní mez znovu: ");
    }

    // Rekapitulace zadaných hodnot
    Console.WriteLine();
    Console.WriteLine("==================================");
    Console.WriteLine($"Počet generovaných čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}");
    Console.WriteLine("==================================");
    Console.WriteLine();

    // Jádro konkrétního algortimu 

    // Deklarace pole a alokace v paměti
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru náhodných čísel
    Random myRandNumb = new Random();

    Console.WriteLine("Náhodná čísla:");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        // Generování i-tého náhodného čísla
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine();

    // Seřazení čísel algoritmem Bubble sort - SESTUPNĚ (od největšího po nejmenší)
    for (int i = 0; i < myRandNumbs.Length - 1; i++)
    {
        // Vnitřní cyklus porovnává vždy dvě sousední čísla
        for (int j = 0; j < myRandNumbs.Length - 1 - i; j++)
        {
            // Pro sestupné řazení prohazujeme, když je levý prvek MENŠÍ než pravý
            if (myRandNumbs[j] < myRandNumbs[j + 1])
            {
                int temp = myRandNumbs[j];
                myRandNumbs[j] = myRandNumbs[j + 1];
                myRandNumbs[j + 1] = temp;
            }
        }
    }

    Console.WriteLine();
    Console.WriteLine("Seřazená čísla (sestupně):");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine();

    // Získání unikátních hodnot
    // Pole je seřazené sestupně, takže stejné hodnoty jdou vždy hned za sebou.
    // Stačí tedy uložit prvek jen tehdy, když se liší od posledního uloženého.
    int[] unique = new int[myRandNumbs.Length];
    int uniqueCount = 0;

    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        // První hodnotu uložíme vždy, každou další jen když se liší od předchozí unikátní
        if (uniqueCount == 0 || myRandNumbs[i] != unique[uniqueCount - 1])
        {
            unique[uniqueCount] = myRandNumbs[i];
            uniqueCount++;
        }
    }

    Console.WriteLine();
    Console.WriteLine($"Počet unikátních hodnot: {uniqueCount}");
    Console.WriteLine();

    // Dotaz na tři požadovaná místa v unikátním pořadí
    int[] places = new int[3];

    for (int i = 0; i < places.Length; i++)
    {
        Console.Write($"Zadejte {i + 1}. požadované místo: ");

        int place;
        // Dotaz opakujeme, dokud uživatel nezadá platné místo
        while (true)
        {
            if (!int.TryParse(Console.ReadLine(), out place))
            {
                Console.Write($"Nezadali jste celé číslo! Zadejte {i + 1}. požadované místo znovu: ");
                continue;
            }

            if (place < 1)
            {
                Console.Write($"Místo musí být přirozené číslo (1 nebo více)! Zadejte {i + 1}. požadované místo znovu: ");
                continue;
            }

            if (place > uniqueCount)
            {
                Console.Write($"V poli je jen {uniqueCount} unikátních hodnot, místo {place} neexistuje! Zadejte {i + 1}. požadované místo znovu: ");
                continue;
            }

            break;   // Místo je v pořádku, můžeme pokračovat
        }

        places[i] = place;
    }

    // Výpis stupňů vítězů
    Console.WriteLine();
    Console.WriteLine("==================================");
    Console.WriteLine("Stupně vítězů (unikátní pořadí):");
    for (int i = 0; i < places.Length; i++)
    {
        // Uživatel zadává místo od 1, pole indexujeme od 0 - proto "- 1"
        Console.WriteLine($"{places[i]}. místo: {unique[places[i] - 1]}");
    }
    Console.WriteLine("==================================");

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
