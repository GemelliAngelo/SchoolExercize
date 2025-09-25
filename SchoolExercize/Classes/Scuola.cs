using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolExercize.Classes
{
    internal class Scuola
    {
        List<Persona> scuola = new();

        public void AggiungiMembro(Persona persona)
        {
            scuola.Add(persona);
        }

        public void StampaTutti()
        {
            Console.WriteLine("Ecco tutti i membri della scuola");
            Console.WriteLine("----------------");

            foreach (var item in scuola)
            {
                Console.WriteLine(item.Presentati());
                Console.WriteLine($"{item.Nome} {item.Cognome}");
                Console.WriteLine($"{item.Eta} - {item.GetType().Name}");
                Console.WriteLine("----------------");
            }
        }
    }
}
