using SchoolExercize.Enums;
using SchoolExercize.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolExercize.Classes
{
    public class Bidello : Persona, IRetribuito
    {
        public static int euroOra { get; set; } = 11;

        public Genere Genere { get; set; }

        public Bidello(string nome, string cognome, int eta, Genere genere) : base(nome, cognome, eta)
        {
            Genere = genere;
        }

        public void Pulisci()
        {
            if (Genere == Genere.Maschio)
            {

                Console.WriteLine("Il bidello pulisce");
            }
            else
            {
                Console.WriteLine("La bidella pulisce");
            }
        }

        public override string Presentati()
        {
            switch (Genere)
            {
                case Genere.Maschio:
                    return "Ciao sono un bidello";
                case Genere.Femmina:
                    return "Ciao sono una bidella";
                default:
                    return "";
            }
        }

        public static void CalcolaStipendio()
        {
            Console.WriteLine($"Il bidello guadgna € {Convert.ToString(euroOra * 8 * 20)} al mese");
            Console.WriteLine("----------------");
        }

    }
}
