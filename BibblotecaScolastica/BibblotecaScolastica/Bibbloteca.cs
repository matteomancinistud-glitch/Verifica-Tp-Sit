using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace BibblotecaScolastica
{
    internal class Bibbloteca
    {
        public string Indirizzo { get; set; }
        public string Nome { get; set; }
        public int OrarioAp { get; set; }
        public int OrarioCh { get; set; }
        public List<string> ElencoLibri { get; private set; }

        public Bibbloteca() { }

        public Bibbloteca(string nome, string indirizzo, int orarioAp, int orarioCh, List<String> elncoLibri)
        {
            Indirizzo = indirizzo;
            Nome = nome;
            OrarioAp = orarioAp;
            OrarioCh = orarioCh;
            ElencoLibri = elncoLibri;
        }

        public int SalvaLibri() // modifica per fare il pull
        {
            
            int num = 0;
            foreach (string in ElencoLibri)
            {
                num++;
            }
            return num;
        }
    }
}
