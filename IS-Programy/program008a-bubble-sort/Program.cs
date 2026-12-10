Console.Clear();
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
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        // Generování i-tého náhodného čísla
        myRandNumbs[i] = myRandNumb.Next(lowerBound, upperBound + 1);
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine();

    // Seřazení čísel algoritmem Bubble sort (vzestupně - od nejmenšího po největší)
    int comparisons = 0;   // Počet provedených porovnání
    int swaps = 0;         // Počet provedených výměn

    // Vnější cyklus určuje, kolikrát "probublávání" zopakujeme
    for (int i = 0; i < myRandNumbs.Length - 1; i++)
    {
        // Vnitřní cyklus porovnává vždy dvě sousední čísla
        // "length - 1 - i" - koncová část pole je už seřazená, proto ji vynecháváme
        for (int j = 0; j < myRandNumbs.Length - 1 - i; j++)
        {
            comparisons++;

            // Je-li levý prvek větší než pravý, prohodíme je
            if (myRandNumbs[j] > myRandNumbs[j + 1])
            {
                int temp = myRandNumbs[j];
                myRandNumbs[j] = myRandNumbs[j + 1];
                myRandNumbs[j + 1] = temp;
                swaps++;
            }
        }
    }

    // Výpis seřazených čísel
    Console.WriteLine();
    Console.WriteLine("Seřazená čísla pomocí metody Bubble sort:");
    for (int i = 0; i < myRandNumbs.Length; i++)
    {
        Console.Write($"{myRandNumbs[i]}; ");
    }
    Console.WriteLine();

    // Analýza algoritmu - kolik porovnání a výměn bylo potřeba
    Console.WriteLine();
    Console.WriteLine("==================================");
    Console.WriteLine($"Počet porovnání: {comparisons}");
    Console.WriteLine($"Počet výměn: {swaps}");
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