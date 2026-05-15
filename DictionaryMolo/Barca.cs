using System;

namespace DictionaryMolo
{
    public class Barca
    {
        private string nome;
        private string nomeCapitano;
        private int numeroEquipaggio;
        private int carico;

        public Barca(string nome, string nomeCapitano,
                     int numeroEquipaggio, int carico)
        {
            this.nome = nome;
            this.nomeCapitano = nomeCapitano;
            this.numeroEquipaggio = numeroEquipaggio;
            this.carico = carico;
        }

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        public int Carico
        {
            get { return carico; }

            set
            {
                if (value >= 1 && value <= 10)
                    carico = value;
            }
        }

        public override string ToString()
        {
            return $"Nome: {nome}, Capitano: {nomeCapitano}, Equipaggio: {numeroEquipaggio}, Carico: {carico}";
        }
    }
}