Console.Clear();
string again = "a";
// .ToLower() převede vstup na malá písmena, takže program bude pokračovat při zadávání "a" tak i "A"
while(again.ToLower() == "a" )
{
    Console.WriteLine();
    Console.Clear();
    Console.WriteLine("******************************************");
    Console.WriteLine("**** Generátor pseudonáhodných čísel *****");
    Console.WriteLine("**** 009b - kombinovaná úloha ************");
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

    Console.WriteLine("Vygenerovaná pseudonáhodná čísla:");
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
    Console.WriteLine("Unikátní hodnoty:");
    for (int i = 0; i < uniqueCount; i++)
    {
        Console.Write($"{unique[i]}; ");
    }
    Console.WriteLine();

    // Analýza vybraných pořadí (2., 3. a 5. unikátní hodnota)
    Console.WriteLine();
    Console.WriteLine("==================================");
    Console.WriteLine("Analýza vybraných pořadí:");

    Console.WriteLine(uniqueCount >= 2
        ? $"2. unikátní pořadí (výška obrazce): {unique[1]}"
        : "2. unikátní pořadí (výška obrazce): neexistuje");

    Console.WriteLine(uniqueCount >= 3
        ? $"3. unikátní pořadí (číslo A): {unique[2]}"
        : "3. unikátní pořadí (číslo A): neexistuje");

    Console.WriteLine(uniqueCount >= 5
        ? $"5. unikátní pořadí (číslo B): {unique[4]}"
        : "5. unikátní pořadí (číslo B): neexistuje");

    Console.WriteLine("==================================");

    // Výpočet NSD a NSN z 3. a 5. unikátního pořadí
    if (uniqueCount < 5)
    {
        // Na výpočet potřebujeme alespoň 5 unikátních hodnot
        Console.WriteLine();
        Console.WriteLine($"Pole neobsahuje alespoň 5 unikátních hodnot (má jen {uniqueCount}), NSD a NSN nelze vypočítat.");
    }
    else
    {
        int a = unique[2];   // 3. unikátní pořadí
        int b = unique[4];   // 5. unikátní pořadí

        if (a <= 0 || b <= 0)
        {
            // Nula ani záporné číslo pro NSD/NSN nepoužíváme
            Console.WriteLine();
            Console.WriteLine($"Číslo A = {a} nebo číslo B = {b} je nulové či záporné, NSD a NSN nepočítáme.");
        }
        else
        {
            // Euklidův algoritmus - největší společný dělitel (NSD)
            int x = a;
            int y = b;
            while (y != 0)
            {
                int remainder = x % y;
                x = y;
                y = remainder;
            }
            int nsd = x;

            // NSN(a, b) = |a * b| / NSD(a, b)
            // Nejprve dělíme a teprve pak násobíme - zmenšíme riziko přetečení rozsahu
            int nsn = (a / nsd) * b;

            Console.WriteLine();
            Console.WriteLine($"NSD({a}, {b}) = {nsd}");
            Console.WriteLine($"NSN({a}, {b}) = {nsn}");
        }
    }
    Console.WriteLine("==================================");

    // Obrazec - rovnoramenný trojúhelník, jehož výšku určuje 2. unikátní pořadí
    Console.WriteLine();

    if (uniqueCount < 2 || unique[1] < 3)
    {
        // Bez 2. unikátní hodnoty (nebo je-li příliš malá) obrazec nekreslíme
        Console.WriteLine("Obrazec nelze vykreslit - chybí 2. unikátní hodnota nebo je menší než 3.");
    }
    else
    {
        int height = unique[1];

        Console.WriteLine($"Obrazec (výška {height} - rovnoramenný trojúhelník):");

        for (int row = 1; row <= height; row++)
        {
            // Počet hvězdiček roste o dvě (lichá čísla: 1, 3, 5, ...)
            int stars = 2 * row - 1;

            // Odsazení zleva se každým řádkem zmenšuje, tím je trojúhelník vycentrovaný
            int spaces = height - row;

            Console.Write(new string(' ', spaces));
            Console.WriteLine(new string('*', stars));
        }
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
