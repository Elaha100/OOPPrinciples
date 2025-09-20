using System;

namespace OOPprinciples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // --- Inkapsling-demo ---
        
var användare = new Användare();
            användare.SetLösenord("hemligt123");
            Console.WriteLine(användare.KollaLösenord("felLösenord"));  // False
            Console.WriteLine(användare.KollaLösenord("hemligt123"));   // True

            // (Din kod för Arv/Polymorfism/Abstraktion kan också köras här)
        }
    }
}