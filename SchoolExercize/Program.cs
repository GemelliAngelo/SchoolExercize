using Bogus;
using SchoolExercize.Classes;
using SchoolExercize.Enums;
using SchoolExercize.Interfaces;

namespace SchoolExercize
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string? inputOption;
            Scuola scuola = new();

            do
            {


                do
                {

                    Console.WriteLine("Scegli un'opzione:");
                    Console.WriteLine("1.Visualizza i membri della scuola");
                    Console.WriteLine("2.Aggiungi membro");
                    Console.WriteLine("3.Guarda stipendi");
                    Console.WriteLine("4.Cambia scuola");
                    Console.WriteLine("5.Esci");

                    inputOption = Console.ReadLine();

                }
                while (inputOption != "1" && inputOption != "2" && inputOption != "3" && inputOption != "4" && inputOption != "5");


                switch (inputOption)
                {
                    case "1":

                        var presideGenerator = new Faker<Preside>("it")
                            .CustomInstantiator(setter => new Preside(setter.Name.FirstName(), setter.Name.LastName(), setter.Random.Number(30, 70), setter.PickRandom<Genere>()));

                        foreach (var item in presideGenerator.Generate(1))
                        {
                            scuola.AggiungiMembro(item);
                        }


                        var insegnanteGenerator = new Faker<Insegnante>("it").CustomInstantiator(setter => new Insegnante(setter.Name.FirstName(), setter.Name.LastName(), setter.Random.Number(30, 70), setter.Lorem.Word()));

                        foreach (var item in insegnanteGenerator.Generate(15))
                        {
                            scuola.AggiungiMembro(item);
                        }

                        var studenteGenerator = new Faker<Studente>("it")
                            .CustomInstantiator(setter => new Studente(setter.Name.FirstName(), setter.Name.LastName(), setter.Random.Number(30, 70), setter.Random.AlphaNumeric(8)));

                        foreach (var item in studenteGenerator.Generate(30))
                        {
                            scuola.AggiungiMembro(item);
                        }

                        var bidelloGenerator = new Faker<Bidello>("it").CustomInstantiator(setter => new Bidello(setter.Name.FirstName(), setter.Name.LastName(), setter.Random.Number(30, 70), setter.PickRandom<Genere>()));

                        foreach (var item in bidelloGenerator.Generate(10))
                        {
                            scuola.AggiungiMembro(item);
                        }


                        scuola.StampaTutti();
                        break;

                    case "2":

                        string? inputRuolo;

                        do
                        {

                            Console.WriteLine("Qual è il ruolo?");
                            Console.WriteLine("1.Preside");
                            Console.WriteLine("2.Studente");
                            Console.WriteLine("3.Insegnante");
                            Console.WriteLine("4.Bidello");
                            Console.WriteLine("5.Esci");
                            inputRuolo = Console.ReadLine();

                        }
                        while (inputRuolo != "1" && inputRuolo != "2" && inputRuolo != "3" && inputRuolo != "4" && inputRuolo != "5");

                        Console.WriteLine("Inserisci i dati");

                        Console.Write("Nome: ");
                        string? nome = Console.ReadLine();
                        Console.Write("Cognome: ");
                        string? cognome = Console.ReadLine();
                        Console.Write("Eta: ");
                        int eta = Convert.ToInt32(Console.ReadLine());

                        if (inputRuolo == "1")
                        {
                            Console.Write("Genere: ");
                            string? genere = Console.ReadLine();

                            if (genere == "maschio")
                            {
                                Preside preside = new(nome, cognome, eta, Genere.Maschio);
                                scuola.AggiungiMembro(preside);
                                Console.WriteLine($"Il preside {nome} {cognome} è stato aggiunto alla scuola");
                            }
                            else
                            {
                                Preside preside = new(nome, cognome, eta, Genere.Maschio);
                                scuola.AggiungiMembro(preside);
                                Console.WriteLine($"La preside {nome} {cognome} è stata aggiunta alla scuola");
                            }
                        }
                        else if (inputRuolo == "2")
                        {
                            Studente studente = new(nome, cognome, eta, new Random().Next().ToString());
                            scuola.AggiungiMembro(studente);
                            Console.WriteLine($"Lo studente {nome} {cognome} è stato aggiunto alla scuola");
                        }
                        else if (inputRuolo == "3")
                        {

                            Console.Write("Materia: ");
                            string? materia = Console.ReadLine();
                            Insegnante insegnante = new(nome, cognome, eta, materia);
                            scuola.AggiungiMembro(insegnante);
                            Console.WriteLine($"L'insegnante {nome} {cognome} è stato aggiunto alla scuola");

                        }
                        else if (inputRuolo == "4")
                        {
                            Console.WriteLine("Genere:");
                            Console.WriteLine("1.Maschio");
                            Console.WriteLine("2.Femmina");
                            string? genere = Console.ReadLine();

                            if (genere == "1")
                            {
                                Bidello bidello = new(nome, cognome, eta, Genere.Maschio);
                                scuola.AggiungiMembro(bidello);
                                Console.WriteLine($"Il bidello {nome} {cognome} è stato aggiunto alla scuola");
                            }
                            else
                            {
                                Bidello bidello = new(nome, cognome, eta, Genere.Femmina);
                                scuola.AggiungiMembro(bidello);
                                Console.WriteLine($"La bidella {nome} {cognome} è stata aggiunta alla scuola");

                            }

                        }

                        break;
                    case "3":
                        Console.WriteLine("----------------");
                        Preside.CalcolaStipendio();
                        Insegnante.CalcolaStipendio();
                        Bidello.CalcolaStipendio();
                        break;
                    case "4":
                        scuola = new();
                        break;

                    default:
                        break;
                }
            } while (inputOption != "5");
        }
    }
}
