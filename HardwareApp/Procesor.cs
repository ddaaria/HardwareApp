using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HardwareApp
{
    public class Procesor : Componenta
    {
        public int NrNuclee;
        public double Frecventa;
        public string TipSocket;

        public Procesor()
        {

        }

        public Procesor(string nume, string producator, float pret, int anFabricatie, string descriere, int NrNuclee, double Frecventa, string TipSocket) :base(nume, producator, pret, anFabricatie, descriere)
        {
            this.NrNuclee = NrNuclee;
            this.Frecventa = Frecventa;
            this.TipSocket = TipSocket;
        }
    }
}
