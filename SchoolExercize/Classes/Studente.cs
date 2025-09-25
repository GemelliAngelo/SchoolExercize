using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolExercize.Classes
{
    public class Studente : Persona
    {
        public string? Matricola { get; set; }

        public Studente(string nome, string cognome, int eta, string matricola) : base(nome, cognome, eta)
        {
            Matricola = matricola;
        }

        public void Studia()
        {
            Console.WriteLine("Lo studente studia");
        }

        public override string Presentati()
        {
            return $"Ciao sono lo studente numero {Matricola}";
        }

    }
}
