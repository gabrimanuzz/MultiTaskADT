using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova
{
    internal class Ordine
    {
        static int idCounter = 0;

        public int Id { get; private set; }
        public string Prodotto { get; set; }

        public Ordine(string prodotto)
        {
            Id = ++idCounter;
            Prodotto = prodotto;
        }
    }
}
