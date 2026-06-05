using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bioskop
{
    class Klasa
    {
        private static string imeiprezime;
        private static string film;
        private static string datum;
        private static string brojmesta;
        private static string cenakarte;
        private static string reziser;
        private static string trajanje;
        private static string hrana;
        private static string pice;

        public static string Imeiprezime { get => imeiprezime; set => imeiprezime = value; }
        public static string Film { get => film; set => film = value; }
        public static string Datum { get => datum; set => datum = value; }
        public static string Brojmesta { get => brojmesta; set => brojmesta = value; }
        public static string Cenakarte { get => cenakarte; set => cenakarte = value; }
        public static string Reziser { get => reziser; set => reziser = value; }
        public static string Trajanje { get => trajanje; set => trajanje = value; }
        public static string Hrana { get => hrana; set => hrana = value; }
        public static string Pice { get => pice; set => pice = value; }
    }
}
