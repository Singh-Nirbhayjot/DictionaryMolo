using System;
using System.Collections.Generic;

namespace DictionaryMolo
{
    public class Porto
    {
        private Dictionary<int, Barca> portoBarche;

        public Porto()
        {
            portoBarche = new Dictionary<int, Barca>();
        }

        public void RegistraBarche(int numeroDiBarche)
        {
            portoBarche = new Dictionary<int, Barca>();
            Random rand = new Random();
            for (int i = 1; i <= numeroDiBarche; i++)
            {
                string nomeBarca = $"Barca_{i}";
                string nomeCapitano = $"Capitano_{i}";

                int equipaggio = rand.Next(2, 11);
                int carico = rand.Next(1, 11);

                Barca nuovaBarca = new Barca(
                    nomeBarca,
                    nomeCapitano,
                    equipaggio,
                    carico
                );

                portoBarche.Add(i, nuovaBarca);
            }
        }

        public void GestisciPartenze(int numero)
        {
            int cont = 0;
            List<int> daRimuovere= new List<int>();
           foreach(var barca in portoBarche)  
            {
                if (barca.Value.Carico == numero) //controlla il Value della barca, non la chiave
                {
                    daRimuovere.Add(barca.Key); 

                }
            }

           foreach(int chiave in daRimuovere)
            {
                Console.WriteLine($"Barca ID {chiave} nome {portoBarche[chiave].Nome} con carico {portoBarche[chiave].Carico} è partita!");//stampa il nome della barca che è partita
                portoBarche.Remove(chiave);//rimuove la barca dal porto usando la chiave, non il numero inserito dall'utente
                cont++;
            }
           if(cont > 5)
            {
                Console.WriteLine("Il porto si sta svuotando rapidamente! Più di 5 barche sono partite in un solo turno!");
            }
        }

        public int NumeroBarche()
        {
            return portoBarche.Count;
        }
    }
}