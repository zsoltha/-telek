using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace etelek
{
    internal class Etel
    {
        public string Nev { get; set; }
        public int Ido { get; set; }
        public string Kategoria { get; set; }
        public string Nehezseg { get; set; }

        public override string ToString() =>
            $"Neve: {Nev} \n" +
            $"Elkészítés ideje(percben): {Ido}\n" +
            $"Kategoria: {Kategoria}\n" +
            $"Elkészítés nehézsége: {Nehezseg}\n";

        public Etel(string s) 
        {
            var v = s.Split(';');
            Nev = v[0];
            Ido = Convert.ToInt32(v[1]);
            Kategoria = v[2];
            Nehezseg = v[3];
        }


    }
}
