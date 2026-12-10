﻿Console.Clear();
string again = "a";
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A"
while(again.ToLower() == "a" )
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("**** Generátor pseudonáhodných čísel *****");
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
    // Výpis zadaných hodnot do jednoho řádku
    Console.WriteLine($"Počet generovaných čísel: {n}; Dolní mez: {lowerBound}; Horní mez: {upperBound}");
    Console.WriteLine("==================================");
    Console.WriteLine();

    // Jádro konkrétního algortimu 
    

    // Deklarace pole a alokace v paměti
    int[] myRandNumbs = new int[n];

    // Inicializace generátoru náhodných čísel
    Random myRandNumb = new Random();

    Console.WriteLine("Náhodná čísla:");
    for(int i = 0; i < myRandNumbs.Length; i++ )
    {
        // Generování i-tého náhodného čísla
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound+1);
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine();

    // Hledání extrémů začneme od prvního prvku pole (index 0)
    int max = myRandNumbs[0];       // Zatím považujeme první prvek za maximum
    int maxPosition = 0;            // Pozice (index) zatím nalezeného maxima
    int min = myRandNumbs[0];       // Zatím považujeme první prvek za minimum
    int minPosition = 0;            // Pozice (index) zatím nalezeného minima

    // Projdeme zbytek pole (od indexu 1) a porovnáváme s dosavadním extrémem
    for(int i = 1; i < myRandNumbs.Length; i++)
    {
        // Ostrá nerovnost ">" zajistí, že při stejné hodnotě zůstane uložena PRVNÍ pozice
        if(myRandNumbs[i] > max)
        {
            max = myRandNumbs[i];
            maxPosition = i;
        }

        // Stejně u minima - ostrá nerovnost "<" = první výskyt minima
        if(myRandNumbs[i] < min)
        {
            min = myRandNumbs[i];
            minPosition = i;
        }
    }

    // Výpis výsledků
    Console.WriteLine();
    Console.WriteLine("==================================");
    Console.WriteLine($"Maximum: {max}");
    Console.WriteLine($"Pozice prvního maxima: {maxPosition}");
    Console.WriteLine($"Minimum: {min}");
    Console.WriteLine($"Pozice prvního minima: {minPosition}");
    Console.WriteLine("==================================");

    // Rozšíření: zjištění počtu maximálních hodnot a všech jejich pozic
    // Maximum už známe, proto stačí pole projít znovu a hledat shodu s hodnotou "max"
    int maxCount = 0;           // Kolikrát se maximum v poli vyskytlo
    string maxPositions = "";   // Přehledný textový seznam všech pozic maxim

    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        if (myRandNumbs[i] == max)
        {
            maxCount++;

            // Za první pozicí oddělovač nepíšeme, před každou další přidáme ", "
            if (maxCount > 1)
            {
                maxPositions += ", ";
            }
            maxPositions += i;
        }
    }

    // Výpis rozšířených výsledků pro maximum
    Console.WriteLine();
    Console.WriteLine("==================================");
    Console.WriteLine($"Počet maximálních hodnot: {maxCount}");
    Console.WriteLine($"Pozice všech maximálních hodnot: {maxPositions}");
    Console.WriteLine("==================================");

    // Rozšíření: zjištění počtu minimálních hodnot a všech jejich pozic
    // Stejný postup jako u maxima, jen porovnáváme s hodnotou "min"
    int minCount = 0;           // Kolikrát se minimum v poli vyskytlo
    string minPositions = "";   // Přehledný textový seznam všech pozic minim

    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        if (myRandNumbs[i] == min)
        {
            minCount++;

            // Za první pozicí oddělovač nepíšeme, před každou další přidáme ", "
            if (minCount > 1)
            {
                minPositions += ", ";
            }
            minPositions += i;
        }
    }

    // Výpis rozšířených výsledků pro minimum
    Console.WriteLine();
    Console.WriteLine("==================================");
    Console.WriteLine($"Počet minimálních hodnot: {minCount}");
    Console.WriteLine($"Pozice všech minimálních hodnot: {minPositions}");
    Console.WriteLine("==================================");

    // Rozšíření: převod maxima z desítkové do dvojkové (binární) soustavy
    // Postup je čistě matematický: postupné celočíselné dělení dvěma a sbírání zbytků po dělení
    // (nepoužíváme hotovou metodu typu Convert.ToString(max, 2))
    Console.WriteLine();
    Console.WriteLine("==================================");
    Console.WriteLine($"Převod maxima ({max}) do binární soustavy:");

    if (max < 0)
    {
        // Záporná čísla se tímto postupem nepřevádějí
        Console.WriteLine("Záporné číslo tímto postupem nepřevádíme.");
    }
    else if (max == 0)
    {
        // Okrajový případ - nula má ve dvojkové soustavě zápis 0
        Console.WriteLine("Binární zápis: 0");
    }
    else
    {
        // Pomocná proměnná, abychom nezničili původní hodnotu v proměnné "max"
        int value = max;

        // Pole pro zbytky po dělení dvěma; 32 bitů stačí pro libovolné kladné číslo typu int
        int[] remainders = new int[32];
        int count = 0;              // Kolik zbytků jsme zatím nasbírali

        // Dokud je co dělit, ukládáme zbytek po dělení dvěma.
        // Zbytky vznikají ODPOSLEDU (nejnižší bit jako první), proto je později vypíšeme pozpátku.
        while (value > 0)
        {
            remainders[count] = value % 2;
            count++;
            value = value / 2;
        }

        // Výpis zbytků ve správném pořadí - od posledního (nejvyššího) k prvnímu
        Console.Write("Binární zápis: ");
        for (int i = count - 1; i >= 0; i--)
        {
            Console.Write(remainders[i]);
        }
        Console.WriteLine();
    }
    Console.WriteLine("==================================");

    // Rozšíření: Fibonacciho posloupnost - počet členů určuje nalezené maximum
    Console.WriteLine();
    Console.WriteLine("==================================");
    Console.WriteLine($"Fibonacciho posloupnost (počet prvků: {max}):");

    // Rozumný horní limit - přibližně od 94. členu už hodnota přeteče i datový typ ulong
    const int maxTerms = 90;

    // Pomocná proměnná, aby původní hodnota v proměnné "max" zůstala zachována
    // (proměnnou "max" ještě používá vykreslení přesýpacích hodin níže)
    int terms = max;

    if (terms <= 0)
    {
        // Okrajový případ - z nekladného počtu členů posloupnost nesestavíme
        Console.WriteLine("Pro nekladný počet členů nelze posloupnost vygenerovat.");
    }
    else
    {
        // Omezení příliš velkého počtu členů, aby nedošlo k přetečení rozsahu
        if (terms > maxTerms)
        {
            Console.WriteLine($"Počet členů je příliš velký, vypíšeme pouze prvních {maxTerms} členů.");
            terms = maxTerms;
        }

        // Posloupnost začíná členy 0 a 1
        ulong a = 0;    // první (předchozí) člen
        ulong b = 1;    // druhý (následující) člen

        for (int i = 0; i < terms; i++)
        {
            // Oddělovač mezi členy píšeme před každým členem kromě prvního
            if (i > 0)
            {
                Console.Write(", ");
            }

            // Výpis aktuálního členu posloupnosti
            Console.Write(a);

            // Posun na další člen - součet dvou bezprostředně předcházejících členů
            ulong next = a + b;
            a = b;
            b = next;
        }
        Console.WriteLine();
    }
    Console.WriteLine("==================================");

    // Vykreslení obrazce přesýpacích hodin
    // Obrazec vykreslujeme pouze tehdy, je-li maximum alespoň 3
    if (max >= 3)
    {
        Console.WriteLine();
        Console.WriteLine("Přesýpací hodiny (výška i šířka = maximum):");

        // Paleta barev - každý řádek obrazce se vykreslí jinou barvou (barvy se cyklicky opakují)
        ConsoleColor[] colors = new ConsoleColor[]
        {
            ConsoleColor.Red,
            ConsoleColor.Green,
            ConsoleColor.Yellow,
            ConsoleColor.Blue,
            ConsoleColor.Magenta,
            ConsoleColor.Cyan
        };

        // Počet řádků obrazce odpovídá maximu
        for (int row = 0; row < max; row++)
        {
            // Barva aktuálního řádku vybraná z palety (modulo zajistí opakování barev)
            Console.ForegroundColor = colors[row % colors.Length];

            // Vzdálenost řádku od bližšího okraje (horního nebo dolního)
            int distance = Math.Min(row, max - 1 - row);

            // Směrem ke středu ubývá vždy o dvě hvězdičky
            int stars = max - 2 * distance;

            // Odsazení zleva, aby byl obrazec vycentrovaný pod sebou
            int spaces = max - stars;

            Console.Write(new string(' ', spaces));

            // Vykreslení hvězdiček řádku (za každou hvězdičkou následuje mezera)
            for (int s = 0; s < stars; s++)
            {
                Console.Write("* ");
            }

            Console.WriteLine();
        }

        // Vrácení původní barvy, aby zbytek textu (dotaz na opakování) nebyl obarvený
        Console.ResetColor();
    }
    else
    {
        // Maximum je příliš malé na to, aby obrazec vypadal jako přesýpací hodiny
        Console.WriteLine();
        Console.WriteLine("Maximum je menší než 3, obrazec se nevykresluje.");
    }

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