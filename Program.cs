using System;

class Program
{
    // Alfabetele polialfabetice
    static string[] alfabete = new string[]
    {
        "FRQSPYMHNJOELKDVAGXTIWBUZC", // alfabet 1
        "SWZCINJTELAFQUMKPXDOVBRGHY", // alfabet 2
        "CITYWLNZEVOMQGUPJFXBRAHSKD"  // alfabet 3
    };

    static string alfabetClar = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    // Criptare
    static string Criptare(string text)
    {
        text = text.ToUpper();
        char[] rezultat = new char[text.Length];

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (c >= 'A' && c <= 'Z')
            {
                int poz = alfabetClar.IndexOf(c);
                int alfabetIndex = i % alfabete.Length;
                rezultat[i] = alfabete[alfabetIndex][poz];
            }
            else
            {
                rezultat[i] = c; // caractere non-litere raman neschimbate
            }
        }

        return new string(rezultat);
    }

    // Decriptare
    static string Decriptare(string text)
    {
        text = text.ToUpper();
        char[] rezultat = new char[text.Length];

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (c >= 'A' && c <= 'Z')
            {
                int alfabetIndex = i % alfabete.Length;
                int poz = alfabete[alfabetIndex].IndexOf(c);
                rezultat[i] = alfabetClar[poz];
            }
            else
            {
                rezultat[i] = c;
            }
        }

        return new string(rezultat);
    }

    static void Main()
    {
        Console.WriteLine("Introduceti textul clar:");
        string text = Console.ReadLine();
        /*
          Micul Print este povestea unui baiat venit de pe o planeta mica, care calatoreste prin Univers si intalneste diferite personaje simbolice. Prin experientele sale, el descopera importanta prieteniei, a responsabilitatii si a lucrurilor esentiale, care nu pot fi vazute cu ochii. Povestea este relatata prin intalnirea sa cu un pilot prabusit in desert
         */

        string criptat = Criptare(text);
        Console.WriteLine("\nText criptat:");
        Console.WriteLine(criptat);

        Console.WriteLine("\nText decriptat:");
        Console.WriteLine(Decriptare(criptat));
    }
}

