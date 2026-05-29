using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HardwareApp
{
    public class Componenta
    {
        public string Nume;
        public string Producator;
        public float Pret;
        public int AnFabricatie;
        public string Descriere;

        public Componenta()
        {

        }

        public Componenta(string Nume, string Producator, float Pret, int AnFabricatie,  string Descriere)
        {
            this.Nume = Nume;
            this.Producator = Producator;
            this.Pret = Pret;
            this.AnFabricatie = AnFabricatie;
            this.Descriere = Descriere;
        }
    }
}
