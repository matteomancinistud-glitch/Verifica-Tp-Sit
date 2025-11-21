using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibblotecaScolastica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Libro libro = new Libro("","",0,"",0);
            Bibbloteca bibbloteca = new Bibbloteca("", "", 0, 0, List<string>);

            int n = 0;

            Console.WriteLine("Inserisci 1 per aggiungere un libro");
            n = int.Parse(Console.ReadLine());

            switch (n) 
            {
                case 0:
                    Console.WriteLine("Inserisci il nome del libro");
                    libro.Titolo = Console.ReadLine();
                    Console.WriteLine("Inserisci il nome dell'autore");
                    libro.Autore = Console.ReadLine();
                break;
            }
        }

    }
}
