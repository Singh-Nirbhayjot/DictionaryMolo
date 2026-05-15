using System;

namespace DictionaryMolo
{
    class Program
    {
        static void Main(string[] args)
        {
            Porto porto = new Porto();

            Random rand = new Random();
            porto.RegistraBarche(rand.Next(5, 16));

            Console.WriteLine($"Barche iniziali: {porto.NumeroBarche()}");

            while (porto.NumeroBarche() > 0)
            {
                Console.Write("\nInserisci un numero da 1 a 10: ");

                int numero;

                while (!int.TryParse(Console.ReadLine(), out numero) ||
                       numero < 1 || numero > 10)
                {
                    Console.Write("Errore. Inserisci un numero da 1 a 10: ");
                }

                porto.GestisciPartenze(numero);

                Console.WriteLine(
                    $"Barche rimaste nel porto: {porto.NumeroBarche()}"
                );
            }

            Console.WriteLine("\nTutte le barche sono partite");
        }
    }
}