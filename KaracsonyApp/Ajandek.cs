using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KaracsonyApp
{
    public class Ajandek
    {
        public string Kod { get; set; }
        public string AjandekNev { get; set; }
        public string Kategoria { get; set; }
        public string Muhely { get; set; }
        public int SulyGramm { get; set; }
        public int GyartasiKoltsegEuro { get; set; }
        public bool Becsomagolva { get; set; }
        public Ajandek(string kod, string ajandeknev, string kategoria, string muhely, int sulygramm, int gyartasikoltsegeuro, bool becsomagolva)
        {
            Kod = kod;
            AjandekNev = ajandeknev;
            Kategoria = kategoria;
            Muhely = muhely;
            SulyGramm = sulygramm;
            GyartasiKoltsegEuro = gyartasikoltsegeuro;
            Becsomagolva = becsomagolva;
        }
        public override string ToString()
        {
            return $"[{Kod}] - {AjandekNev} ({Kategoria} | {Muhely}) -  Súly: {SulyGramm} g | Költség: {GyartasiKoltsegEuro} EUR";
        }
    }
}