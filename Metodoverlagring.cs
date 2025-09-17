class Program
{
    static void Main()
    { // Huvudmetoden
        Console.WriteLine(FormatName("Dalmar", "Ali")); // Anropar metoden med två parametrar
        Console.WriteLine(FormatName("Yusuf", "Ali", "Abukar")); // Anropar metoden med tre parametrar
        Console.WriteLine(FormatName("Anna", "Svensson", true)); // Anropar metoden med två parametrar och en bool
    }

    static string FormatName(string first, string last) // Metod med två parametrar
    {
        return $"{first} {last}"; // Returnerar förnamn och efternamn
    }

    static string FormatName(string first, string middle, string last) // Metod med tre parametrar
    { 
        return $"{first} {middle} {last}"; // Returnerar förnamn, mellannamn och efternamn
    }

    static string FormatName(string first, string last, bool uppercase) // Metod med två parametrar och en bool
    {
        var full = $"{first} {last}"; // Skapar en sträng med förnamn och efternamn
        return uppercase ? full.ToUpper() : full; // Returnerar strängen i versaler om bool är true, annars som den är
    }
}
