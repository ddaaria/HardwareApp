using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HardwareApp
{
    public class PlacaDeBaza : Componenta
    {
        public string SocketSuportat;
        public string Chipset;
        public int NrSlotRAM;
        public string FormatFizic;

        public PlacaDeBaza()
        {

        }

        public PlacaDeBaza(string nume, string producator, float pret,int anFabricatie, string descriere, string SocketSuportat, string Chipset, int NrSlotRAM, string FormatFizic) : base(nume, producator, pret, anFabricatie, descriere)
        {
            this.SocketSuportat = SocketSuportat;
            this.Chipset = Chipset;
            this.NrSlotRAM = NrSlotRAM;
            this.FormatFizic = FormatFizic;
        }
    }
}
