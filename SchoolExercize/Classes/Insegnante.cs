using SchoolExercize.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolExercize.Classes
{
    public class Insegnante : Persona, IRetribuito
    {
        public static int euroOra { get; set; } = 13;

        public string? Materia { get; set; }

        public Insegnante(string nome, string cognome, int eta, string materia) : base(nome, cognome, eta)
        {
            Materia = materia;
        }

        public void Insegna()
        {
            Console.WriteLine("L'insegnante insegna");
        }

        public override string Presentati()
        {
            return $"Ciao sono un insegnante di {Materia}";
        }

        public static void CalcolaStipendio()
        {
            Console.WriteLine($"L'insegnante guadgna € {Convert.ToString(euroOra * 8 * 20)} al mese");
            Console.WriteLine("----------------");
        }

    }
}
