using SchoolExercize.Enums;
using SchoolExercize.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolExercize.Classes
{
    internal class Preside : Persona, IRetribuito
    {
        public Genere Genere { get; set; }
        public static int euroOra { get; set; } = 15;

        public Preside(string nome, string cognome, int eta, Genere genere) : base(nome, cognome, eta)
        {
            Genere = genere;
        }

        public void Comanda()
        {
            if (Genere == Genere.Maschio)
            {
                Console.WriteLine("Il preside comanda");
            }
            else
            {
                Console.WriteLine("La preside comanda");
            }
        }

        public override string Presentati()
        {
            if (Genere == Genere.Maschio)
            {
            return $"Ciao sono il preside";
            }
            else
            {
                return $"Ciao sono la preside";
            }
        }

        public static void CalcolaStipendio()
        {

            Console.WriteLine($"Il preside guadgna €{Convert.ToString(euroOra * 8 * 20)} al mese");
            Console.WriteLine("----------------");
        }

    }
}
