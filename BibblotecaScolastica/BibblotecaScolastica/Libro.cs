using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace BibblotecaScolastica
{
    internal class Libro
    {
        public string Autore { set; get; }
        public string Titolo { set; get; }
        public int Anno { set; get; }
        public string Editore { set; get; }
        public int NPagine { set; get; }

        public Libro() { }
        public Libro(string autore, string titolo, int anno, string editore, int nPagine ) 
        {
            Autore = autore;
            Titolo = titolo;
            Anno = anno;
            Editore = editore;
            NPagine = nPagine;
        }

        public string toString()// classe utilizzata per scrivere in maniera più ordinata
        {
            return $"L'autore è : {Autore}, ha scritto il libro intitolato {Titolo} nell'anno {Anno}\nPubblicato da {Editore}, composto da {NPagine} pagine";
        }

        public string readingTime(int nPagine) // Fa il calcolo del tempo di lettura
        {
            string readTime = "";
            int pagine = nPagine;
            if (pagine < 100)
            {
                readTime = "1h";
            }
            else if (pagine >= 100 && pagine <= 200)
            {
                readTime = "2h";
            }
            else 
            {
                readTime = "più di 2h";
            }

                return readTime;
        }
    }
}
